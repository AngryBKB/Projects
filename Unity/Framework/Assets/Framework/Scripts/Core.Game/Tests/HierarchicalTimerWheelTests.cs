using System;
using System.Collections.Generic;
using Framework.Core;
using NUnit.Framework;

namespace Framework.Core.Game.Tests
{
    [TestFixture]
    public class HierarchicalTimerWheelTests
    {
        private const int TickMs = 10;
        private const int StepMinMs = 3;
        private const int StepMaxMs = 20;

        private Random random;
        private FakeTimeProvider time;
        private HierarchicalTimerWheel wheel;

        [SetUp]
        public void SetUp()
        {
            var seed = Environment.TickCount;
            random = new Random(seed);
            TestContext.WriteLine($"StepSeed={seed}");

            time = new FakeTimeProvider();
            wheel = new HierarchicalTimerWheel(time, CreateDefaultLevels());
        }

        [TearDown]
        public void TearDown()
        {
            if (wheel != null)
            {
                wheel.Dispose();
                wheel = null;
            }

            TimerTaskPool.Clear();
        }

        [TestCase(10)]
        [TestCase(20)]
        [TestCase(100)]
        [TestCase(1000)]
        public void OneShot_TickAlignedDelay_FiresOnTime(int delayMs)
        {
            var fires = new List<int>();
            wheel.AddTimerTask(ToSeconds(delayMs), () => fires.Add(NowMs()));

            var expected = ExpectedFireMs(delayMs);
            StepToMs(expected);

            AssertFiredOnOrAfter(fires, expected);
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [TestCase(5, 10)]
        [TestCase(15, 20)]
        [TestCase(25, 30)]
        [TestCase(999, 1000)]
        public void OneShot_UnalignedDelay_RoundsUpToNextTick(int delayMs, int expectedMs)
        {
            var fires = new List<int>();
            wheel.AddTimerTask(ToSeconds(delayMs), () => fires.Add(NowMs()));

            StepToMs(expectedMs);

            AssertFiredOnOrAfter(fires, expectedMs);
        }

        [Test]
        public void OneShot_1500ms_CrossesToSecondWheel_FiresOnTime()
        {
            var fires = new List<int>();
            wheel.AddTimerTask(1.5f, () => fires.Add(NowMs()));

            StepToMs(1500);

            AssertFiredOnOrAfter(fires, 1500);
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [Test]
        public void OneShot_AddedNearFirstWheelWrap_KeepsAbsoluteDelay()
        {
            StepToMs(990);

            var fires = new List<int>();
            wheel.AddTimerTask(1.5f, () => fires.Add(NowMs()));

            StepToMs(2490);

            AssertFiredOnOrAfter(fires, 2490);
        }

        [Test]
        public void Repeat_10ms_FiresOnceEachPeriod()
        {
            var fires = new List<int>();
            wheel.AddTimerTask(0.01f, () => fires.Add(NowMs()), 0.01f);

            const int periods = 10;
            var expected = ExpectedRepeatFires(TickMs, periods);
            StepToMs(periods * TickMs);

            AssertRepeatCaughtUp(fires, expected);
            Assert.AreEqual(1, wheel.timerTasks.Count);
        }

        [Test]
        public void Repeat_1000ms_KeepsPeriod()
        {
            var fires = new List<int>();
            wheel.AddTimerTask(1f, () => fires.Add(NowMs()), 1f);

            const int periods = 5;
            var expected = ExpectedRepeatFires(1000, periods);
            StepToMs(periods * 1000);

            AssertRepeatCaughtUp(fires, expected);
        }

        [Test]
        public void Repeat_Hitch_FiresOncePerTick()
        {
            var fireCount = 0;
            wheel.AddTimerTask(0.01f, () => fireCount += 1, 0.01f);

            time.TimeMs = 50;
            wheel.Update();

            Assert.AreEqual(5, fireCount);
        }

        [Test]
        public void Repeat_RemoveInCallback_DoesNotReschedule()
        {
            var fires = new List<int>();
            var handle = TimerHandle.empty;
            handle = wheel.AddTimerTask(0.01f, () =>
            {
                fires.Add(NowMs());
                wheel.RemoveTimerTask(handle);
            }, 0.01f);

            var expected = ExpectedFireMs(TickMs);
            StepToMs(50);

            AssertFiredOnOrAfter(fires, expected);
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [Test]
        public void Remove_BeforeExpire_DoesNotFire()
        {
            var fired = false;
            var handle = wheel.AddTimerTask(0.05f, () => fired = true);

            Assert.IsTrue(wheel.RemoveTimerTask(handle));
            StepToMs(100);

            Assert.IsFalse(fired);
            Assert.IsFalse(wheel.RemoveTimerTask(handle));
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [Test]
        public void Remove_OtherTimerInSameSlot_SkippedThisTick()
        {
            var fires = new List<string>();
            var second = TimerHandle.empty;
            second = wheel.AddTimerTask(0.01f, () => fires.Add("second"));
            wheel.AddTimerTask(0.01f, () =>
            {
                fires.Add("first");
                wheel.RemoveTimerTask(second);
            });

            StepToMs(TickMs);

            CollectionAssert.AreEqual(new[] { "first" }, fires);
        }

        [Test]
        public void DelayZero_FiresImmediatelyOnAdd()
        {
            var fired = false;
            wheel.AddTimerTask(0, () => fired = true);

            Assert.IsTrue(fired);
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [Test]
        public void OneShot_CallbackThrows_StillRemovedFromMap()
        {
            wheel.AddTimerTask(0.01f, () => throw new InvalidOperationException("timer"));

            Assert.Throws<InvalidOperationException>(() => StepToMs(TickMs));
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [Test]
        public void AddTimer_NullAction_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => wheel.AddTimerTask(0.01f, null));
        }

        [Test]
        public void Dispose_DuringCallback_DoesNotThrow()
        {
            wheel.AddTimerTask(0.01f, () => wheel.Dispose());

            Assert.DoesNotThrow(() => StepToMs(TickMs));
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        [Test]
        public void Dispose_DuringRepeatHitch_DoesNotThrow()
        {
            var fireCount = 0;
            wheel.AddTimerTask(0.01f, () =>
            {
                fireCount += 1;
                wheel.Dispose();
            }, 0.01f);

            time.TimeMs = 50;
            Assert.DoesNotThrow(() => wheel.Update());
            Assert.AreEqual(1, fireCount);
            Assert.AreEqual(0, wheel.timerTasks.Count);
        }

        private int ExpectedFireMs(int delayMs)
        {
            var expireMs = (int)(time.time * 1000) + delayMs;
            var delayTime = expireMs - time.TimeMs;
            if (delayTime <= 0)
            {
                return time.TimeMs;
            }

            return time.TimeMs + ((delayTime - 1) / TickMs + 1) * TickMs;
        }

        private List<int> ExpectedRepeatFires(int periodMs, int periods)
        {
            var fires = new List<int>(periods);
            var last = time.TimeMs;
            var expireTime = (int)(time.time * 1000) + periodMs;
            for (var i = 0; i < periods; i++)
            {
                var delayTime = expireTime - last;
                var fireMs = delayTime <= 0 ? last : last + ((delayTime - 1) / TickMs + 1) * TickMs;
                fires.Add(fireMs);
                last = fireMs;
                expireTime += periodMs;
            }

            return fires;
        }

        private void StepToMs(int targetMs)
        {
            while (time.TimeMs < targetMs)
            {
                var step = random.Next(StepMinMs, StepMaxMs + 1);
                var next = time.TimeMs + step;
                if (next > targetMs)
                {
                    next = targetMs;
                }

                time.TimeMs = next;
                wheel.Update();
            }
        }

        private int NowMs()
        {
            return time.TimeMs;
        }

        private static void AssertFiredOnOrAfter(List<int> fires, int expectedMs)
        {
            Assert.AreEqual(1, fires.Count, $"fire count, times=[{string.Join(",", fires)}]");
            Assert.GreaterOrEqual(fires[0], expectedMs);
        }

        private static void AssertRepeatCaughtUp(List<int> fires, List<int> expectedWheelTimes)
        {
            Assert.AreEqual(expectedWheelTimes.Count, fires.Count, $"times=[{string.Join(",", fires)}]");
            for (var i = 0; i < fires.Count; i++)
            {
                Assert.GreaterOrEqual(fires[i], expectedWheelTimes[i], $"fire[{i}]");
            }
        }

        private static float ToSeconds(int ms)
        {
            return ms / 1000f;
        }

        private static List<TimerWheelLevel> CreateDefaultLevels()
        {
            return new List<TimerWheelLevel>
            {
                new TimerWheelLevel(100, 10),
                new TimerWheelLevel(60, 1000),
                new TimerWheelLevel(60, 60000),
                new TimerWheelLevel(24, 3600000)
            };
        }

        private sealed class FakeTimeProvider : ITimeProvider
        {
            public int TimeMs;

            public double time
            {
                get { return TimeMs / 1000.0 + 1e-9; }
            }

            public float deltaTime { get; set; }
        }
    }
}
