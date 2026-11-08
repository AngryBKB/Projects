using System;
using System.Collections.Generic;
using Framework.EntityComponent;
using Framework.Logger;
using NUnit.Framework;

namespace Framework.EntityComponent.Tests
{
    [TestFixture]
    public class EntityComponentTests
    {
        private readonly List<Entity> created = new List<Entity>();
        private bool logEnabled;

        [SetUp]
        public void SetUp()
        {
            logEnabled = Log.logEnabled;
            Log.logEnabled = false;
            created.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            for (var i = created.Count - 1; i >= 0; i--)
            {
                var entity = created[i];
                if (entity != null && !entity.isDisposed)
                {
                    ObjectBase.Destroy(entity);
                }
            }

            created.Clear();
            Probe.disableDuringAwake = false;
            Log.logEnabled = logEnabled;
        }

        [Test]
        public void Create_AssignsUniqueIdAndStartsActive()
        {
            var entity = New("root");

            Assert.IsFalse(entity.isDisposed);
            Assert.AreNotEqual(0, entity.instanceId);
            Assert.IsTrue(entity.active);
            Assert.IsTrue(entity.activeSelf);
            Assert.AreEqual(0, entity.childCount);
            Assert.AreEqual("root", entity.name);
        }

        [Test]
        public void Hierarchy_ActiveFollowsParentAndActiveSelf()
        {
            var parent = New("parent");
            parent.SetActive(false);
            var child = New("child", parent);
            var grandchild = New("grandchild", child);

            Assert.IsTrue(child.activeSelf);
            Assert.IsFalse(child.active);
            Assert.IsFalse(grandchild.active);

            child.SetActive(false);
            parent.SetActive(true);

            Assert.IsTrue(parent.active);
            Assert.IsFalse(child.active);
            Assert.IsFalse(grandchild.active);

            child.SetActive(true);

            Assert.IsTrue(child.active);
            Assert.IsTrue(grandchild.active);
        }

        [Test]
        public void SetActive_DuringOnEnable_SettlesBeforeReturning()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();
            probe.onEnable = () => entity.SetActive(false);

            entity.SetActive(false);
            probe.events.Clear();
            entity.SetActive(true);

            Assert.IsFalse(entity.activeSelf);
            Assert.IsFalse(entity.active);
            CollectionAssert.AreEqual(new[] { "enable", "disable" }, probe.events);
        }

        [Test]
        public void SetParent_MovesChildAndRefreshesActive()
        {
            var inactive = New("inactive");
            inactive.SetActive(false);
            var active = New("active");
            var child = New("child", inactive);

            Assert.IsFalse(child.active);

            child.SetParent(active);

            Assert.AreSame(active, child.parent);
            Assert.AreEqual(0, inactive.childCount);
            Assert.AreEqual(1, active.childCount);
            Assert.IsTrue(child.active);

            child.SetParent(null);

            Assert.IsNull(child.parent);
            Assert.AreEqual(0, active.childCount);
            Assert.IsTrue(child.active);
        }

        [Test]
        public void SetParent_RejectsSelfAndDescendant()
        {
            var parent = New("parent");
            var child = New("child", parent);
            var grandchild = New("grandchild", child);

            child.SetParent(child);
            parent.SetParent(grandchild);

            Assert.AreSame(parent, child.parent);
            Assert.AreSame(child, grandchild.parent);
            Assert.IsNull(parent.parent);
            Assert.IsTrue(parent.HasChild(grandchild));
            Assert.IsFalse(grandchild.HasChild(parent));
        }

        [Test]
        public void Find_FindsRootAndContinuesPastSameNameRoot()
        {
            var first = New("SameRoot");
            var second = New("SameRoot");
            var hit = New("Hit", second);

            Assert.IsNull(EntitySystem.current.Find(null));
            Assert.IsNull(EntitySystem.current.Find(string.Empty));
            Assert.IsNull(second.Find(null));

            var root = EntitySystem.current.Find("SameRoot");
            Assert.IsTrue(root == first || root == second);
            Assert.AreSame(hit, EntitySystem.current.Find("SameRoot/Hit"));
            Assert.AreSame(hit, second.Find("Hit"));
            Assert.IsNull(EntitySystem.current.Find("Missing"));
            Assert.IsNull(second.Find("Missing"));
        }

        [Test]
        public void AddComponent_OnActiveEntity_AwakesThenEnables()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();

            Assert.AreSame(entity, probe.entity);
            Assert.AreSame(probe, entity.GetComponent<Probe>());
            CollectionAssert.AreEqual(new[] { "awake", "enable" }, probe.events);
        }

        [Test]
        public void AddComponent_OnInactiveEntity_DefersCallbacksUntilActivated()
        {
            var entity = New("root");
            entity.SetActive(false);
            var probe = entity.AddComponent<Probe>();

            Assert.AreEqual(0, probe.events.Count);

            entity.SetActive(true);

            CollectionAssert.AreEqual(new[] { "awake", "enable" }, probe.events);
        }

        [Test]
        public void SetEnableFalse_DuringAwake_SkipsOnEnableUntilEnabledAgain()
        {
            var entity = New("root");
            Probe.disableDuringAwake = true;
            var probe = entity.AddComponent<Probe>();

            Assert.IsFalse(probe.enabled);
            CollectionAssert.AreEqual(new[] { "awake" }, probe.events);

            probe.SetEnable(true);

            CollectionAssert.AreEqual(new[] { "awake", "enable" }, probe.events);
        }

        [Test]
        public void Ticks_RunOnlyForTheirPhaseWhileEnabled()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();

            EntitySystem.current.Update();
            EntitySystem.current.LateUpdate();
            EntitySystem.current.FixedUpdate();

            Assert.AreEqual(1, probe.updates);
            Assert.AreEqual(1, probe.lateUpdates);
            Assert.AreEqual(1, probe.fixedUpdates);

            probe.SetEnable(false);
            EntitySystem.current.Update();
            EntitySystem.current.LateUpdate();
            EntitySystem.current.FixedUpdate();

            Assert.AreEqual(1, probe.updates);
            CollectionAssert.Contains(probe.events, "disable");

            probe.SetEnable(true);
            EntitySystem.current.Update();

            Assert.AreEqual(2, probe.updates);
        }

        [Test]
        public void Update_DisableThenEnable_DoesNotRunTwiceNextFrame()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();
            probe.onUpdate = () =>
            {
                if (probe.updates == 1)
                {
                    probe.SetEnable(false);
                    probe.SetEnable(true);
                }
            };

            EntitySystem.current.Update();
            EntitySystem.current.Update();

            Assert.AreEqual(2, probe.updates);
        }

        [Test]
        public void Update_ComponentAddedDuringTick_RunsNextFrame()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();
            Probe spawned = null;
            probe.onUpdate = () =>
            {
                if (spawned == null)
                {
                    spawned = entity.AddComponent<Probe>();
                }
            };

            EntitySystem.current.Update();

            Assert.IsNotNull(spawned);
            Assert.AreEqual(0, spawned.updates);

            EntitySystem.current.Update();

            Assert.AreEqual(1, spawned.updates);
            Assert.AreEqual(2, probe.updates);
        }

        [Test]
        public void Update_ExceptionDoesNotSkipLaterComponents()
        {
            var entity = New("root");
            var boom = entity.AddComponent<Probe>();
            boom.onUpdate = () => throw new InvalidOperationException("boom");
            var later = entity.AddComponent<Probe>();

            EntitySystem.current.Update();

            Assert.AreEqual(1, boom.updates);
            Assert.AreEqual(1, later.updates);
        }

        [Test]
        public void Update_NestedTickIsIgnored()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();
            var later = entity.AddComponent<Probe>();
            probe.onUpdate = () =>
            {
                if (probe.updates == 1)
                {
                    EntitySystem.current.Update();
                }
            };

            EntitySystem.current.Update();

            Assert.AreEqual(1, probe.updates);
            Assert.AreEqual(1, later.updates);
        }

        [Test]
        public void Queries_ClearListsAndSearchHierarchy()
        {
            var parent = New("parent");
            var child = New("child", parent);
            child.SetActive(false);
            var parentProbe = parent.AddComponent<Probe>();
            var childProbe = child.AddComponent<Probe>();
            var second = parent.AddComponent<Probe>();
            var host = New("host");
            var hidden = New("hidden", host);
            hidden.SetActive(false);
            var hiddenProbe = hidden.AddComponent<Probe>();

            Assert.AreSame(parentProbe, parent.GetComponent<Probe>());

            var components = new List<ComponentBase> { null };
            parent.GetComponents(components);
            Assert.AreEqual(2, components.Count);
            CollectionAssert.Contains(components, parentProbe);
            CollectionAssert.Contains(components, second);

            var typed = new List<Probe> { null };
            parent.GetComponents(typed);
            Assert.AreEqual(2, typed.Count);
            CollectionAssert.Contains(typed, parentProbe);
            CollectionAssert.Contains(typed, second);

            var children = new List<Entity> { parent };
            parent.GetChildren(children);
            CollectionAssert.AreEqual(new[] { child }, children);

            Assert.AreSame(parentProbe, child.GetComponentInParent<Probe>());
            Assert.IsNull(host.GetComponentInChildren<Probe>());
            Assert.AreSame(hiddenProbe, host.GetComponentInChildren<Probe>(true));
            Assert.AreSame(childProbe, child.GetComponent<Probe>());
        }

        [Test]
        public void GetComponentInChildren_IncludesOwnComponentWhenInactive()
        {
            var entity = New("root");
            entity.SetActive(false);
            var probe = entity.AddComponent<Probe>();

            Assert.AreSame(probe, entity.GetComponentInChildren<Probe>());
        }

        [Test]
        public void GetComponentInParent_IncludeInactiveFindsInactiveAncestor()
        {
            var parent = New("parent");
            var child = New("child", parent);
            var grandchild = New("grandchild", child);
            var probe = child.AddComponent<Probe>();
            parent.SetActive(false);

            Assert.IsNull(grandchild.GetComponentInParent<Probe>());
            Assert.AreSame(probe, grandchild.GetComponentInParent<Probe>(true));
        }

        [Test]
        public void DestroyEntity_DestroysChildrenBeforeOwnComponents()
        {
            var parent = New("parent");
            var child = New("child", parent);
            var events = new List<string>();
            var childProbe = child.AddComponent<Probe>();
            childProbe.onDestroy = () => events.Add("child");
            var parentProbe = parent.AddComponent<Probe>();
            parentProbe.onDestroy = () => events.Add("parent");

            ObjectBase.Destroy(parent);

            CollectionAssert.AreEqual(new[] { "child", "parent" }, events);
            Assert.IsTrue(parent.isDisposed);
            Assert.IsTrue(child.isDisposed);
            Assert.IsTrue(parentProbe.isDisposed);
            Assert.IsTrue(childProbe.isDisposed);
            Assert.AreEqual(0, childProbe.updates + parentProbe.updates);
        }

        [Test]
        public void Destroy_ContinuesAfterChildOrComponentCallbackThrows()
        {
            var parent = New("parent");
            var first = New("first", parent);
            var second = New("second", parent);
            var bomb = first.AddComponent<Probe>();
            bomb.onDestroy = () => throw new InvalidOperationException("child");
            var sibling = second.AddComponent<Probe>();
            var parentBomb = parent.AddComponent<Probe>();
            parentBomb.onDestroy = () => throw new InvalidOperationException("parent");

            Assert.DoesNotThrow(() => ObjectBase.Destroy(parent));

            Assert.IsTrue(first.isDisposed);
            Assert.IsTrue(second.isDisposed);
            Assert.IsTrue(bomb.isDisposed);
            Assert.IsTrue(sibling.isDisposed);
            Assert.IsTrue(sibling.destroyed);
            Assert.IsTrue(parentBomb.destroyed);
        }

        [Test]
        public void DestroyComponent_RemovesItAndSurvivesOnDestroyException()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();
            probe.onDestroy = () => throw new InvalidOperationException("component");

            Assert.Throws<InvalidOperationException>(() => ObjectBase.Destroy(probe));

            Assert.IsTrue(probe.isDisposed);
            Assert.IsNull(probe.entity);
            Assert.IsNull(probe.name);
            Assert.DoesNotThrow(() => probe.name = "ignored");
            Assert.IsFalse(entity.isDisposed);
            Assert.IsNull(entity.GetComponent<Probe>());

            EntitySystem.current.Update();
            Assert.AreEqual(0, probe.updates);
        }

        [Test]
        public void Destroy_InactiveComponentNeverAwoken_SkipsOnDestroy()
        {
            var entity = New("root");
            entity.SetActive(false);
            var probe = entity.AddComponent<Probe>();

            ObjectBase.Destroy(entity);

            Assert.IsFalse(probe.destroyed);
            Assert.AreEqual(0, probe.events.Count);
            Assert.IsTrue(probe.isDisposed);
        }

        [Test]
        public void DestroyedObject_RejectsFurtherHierarchyChanges()
        {
            var parent = New("parent");
            var child = New("child");
            var probe = parent.AddComponent<Probe>();
            ObjectBase.Destroy(parent);

            Assert.DoesNotThrow(() => parent.SetActive(true));
            Assert.DoesNotThrow(() => child.SetParent(parent));
            Assert.IsNull(child.parent);
            Assert.IsNull(parent.AddComponent<Probe>());
            Assert.DoesNotThrow(() => probe.SetEnable(true));
            Assert.DoesNotThrow(() => ObjectBase.Destroy(parent));
            Assert.DoesNotThrow(() => ObjectBase.Destroy((Entity)null));
            Assert.DoesNotThrow(() => ObjectBase.Destroy((ComponentBase)null));
        }

        [Test]
        public void ComponentName_RenamesEntityUntilDestroyed()
        {
            var entity = New("root");
            var probe = entity.AddComponent<Probe>();

            probe.name = "renamed";

            Assert.AreEqual("renamed", entity.name);
            Assert.AreEqual("Probe", probe.ToString());
        }

        [Test]
        public void ToString_IncludesHierarchyAndActiveFlags()
        {
            var parent = New("parent");
            var child = New("child", parent);

            Assert.AreEqual("parent/child(active:True activeSelf:True)", child.ToString());
        }

        [Test]
        public void GetChildren_FiltersByEntityType()
        {
            var parent = New("parent");
            var typed = new TypedEntity("typed", parent);
            created.Add(typed);
            New("plain", parent);

            var matches = parent.GetChildren<TypedEntity>();

            Assert.AreEqual(1, matches.Length);
            Assert.AreSame(typed, matches[0]);
            Assert.AreSame(typed, parent.GetChild<TypedEntity>());
            Assert.AreSame(typed, parent.GetChild("typed"));
        }

        [Test]
        public void EntityOwnerExtensions_UseOwnerOrReturnDefault()
        {
            var entity = New("root");
            var owner = new Owner(entity);
            var probe = owner.AddComponent<Probe>();

            Assert.AreSame(entity, owner.GetEntity());
            Assert.IsNull(owner.GetEntityParent());
            Assert.AreSame(probe, owner.GetComponent<Probe>());

            object missing = "not-an-owner";
            Assert.IsNull(missing.GetEntity());
            Assert.IsNull(missing.GetEntityParent());
            Assert.IsNull(missing.GetComponent<Probe>());
            Assert.IsNull(missing.AddComponent<Probe>());

            var empty = new Owner(null);
            Assert.IsNull(empty.GetEntityParent());
        }

        [Test]
        public void ObjectId_SkipsZeroAndIncreases()
        {
            var first = ObjectID.Next();
            var second = ObjectID.Next();

            Assert.AreNotEqual(0, first);
            Assert.AreNotEqual(0, second);
            Assert.Greater(second, first);
        }

        private Entity New(string name, Entity parent = null)
        {
            var entity = new Entity(name, parent);
            created.Add(entity);
            return entity;
        }

        public class TypedEntity : Entity
        {
            public TypedEntity(string name, Entity parent) : base(name, parent)
            {
            }
        }

        public sealed class Owner : IEntityOwner
        {
            private readonly Entity entity;

            public Owner(Entity entity)
            {
                this.entity = entity;
            }

            public Entity GetEntity()
            {
                return entity;
            }

            public T GetComponent<T>()
            {
                return entity == null ? default : entity.GetComponent<T>();
            }

            public T GetComponentInParent<T>()
            {
                return entity == null ? default : entity.GetComponentInParent<T>();
            }

            public T AddComponent<T>() where T : ComponentBase, new()
            {
                return entity == null ? default : entity.AddComponent<T>();
            }
        }

        public sealed class Probe : ComponentBase, IAwakeSystem, IEnableSystem, IDisableSystem, IUpdateSystem, ILateUpdateSystem, IFixedUpdateSystem, IDestroySystem
        {
            public static bool disableDuringAwake;
            public readonly List<string> events = new List<string>();
            public int updates;
            public int lateUpdates;
            public int fixedUpdates;
            public bool destroyed;
            public Action onAwake;
            public Action onEnable;
            public Action onDisable;
            public Action onDestroy;
            public Action onUpdate;

            public void Awake()
            {
                events.Add("awake");
                if (disableDuringAwake)
                {
                    SetEnable(false);
                }

                onAwake?.Invoke();
            }

            public void OnEnable()
            {
                events.Add("enable");
                onEnable?.Invoke();
            }

            public void OnDisable()
            {
                events.Add("disable");
                onDisable?.Invoke();
            }

            public void Update()
            {
                updates++;
                onUpdate?.Invoke();
            }

            public void LateUpdate()
            {
                lateUpdates++;
            }

            public void FixedUpdate()
            {
                fixedUpdates++;
            }

            public void OnDestroy()
            {
                destroyed = true;
                events.Add("destroy");
                onDestroy?.Invoke();
            }
        }
    }
}
