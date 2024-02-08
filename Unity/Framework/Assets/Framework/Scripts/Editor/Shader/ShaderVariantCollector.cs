using System;
using System.Collections.Generic;
using System.Reflection;
using Framework.Logger;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Framework.Editor
{
    public class ShaderVariantCollector
    {
        private ShaderVariantCollectContext context;
        
        public void Collect(BuildTarget buildTarget)
        {
            var buildSettings = BuildSettings.GetDefault();
            var shaderVariantSettings = buildSettings.GetShaderVariantSettings();
            if (string.IsNullOrEmpty(shaderVariantSettings.savePath))
            {
                throw new Exception("save path is null.");
            }
            
            context = new ShaderVariantCollectContext()
            {
                buildTarget = buildTarget,
                settings = shaderVariantSettings,
            };

            PrepareCollect();
            CollectMaterials(buildSettings.GetAssetSettings());
            CreateCollectScene();
            Collect();

            context.collectComplete += EndCollect;
        }

        private void PrepareCollect()
        {
            EditorSceneManager.SaveOpenScenes();
            context.savedScene = SceneManager.GetActiveScene().path;
            
            var type = Assembly.Load("UnityEditor").GetType("UnityEditor.GameView");
            EditorWindow.GetWindow(type, false, "GameView", true);
        }

        private void CollectMaterials(AssetSettings settings)
        {
            var buildContext = new BuildContext();
            var parameters = new BuildParameters()
            {
                buildTarget = context.buildTarget,
                assetSettings = settings
            };

            buildContext.Init(parameters);
            var buildTasks = new List<IBuildTask>() { new CollectAssetTask() };

            foreach (var task in buildTasks)
            {
                try
                {
                    task.Run(buildContext);
                }
                catch (Exception e)
                {
                    Debug.LogError($"{task.GetType()} build failed: {e}");
                    break;
                }
            }

            var materialType = typeof(Material);
            var materials = new List<string>();
            var buildBundleInfos = buildContext.buildBundleInfos;
            foreach (var buildBundleInfo in buildBundleInfos.Values)
            {
                foreach (var buildAssetInfo in buildBundleInfo.assetInfos)
                {
                    if (buildAssetInfo.assetType == materialType)
                    {
                        materials.Add(buildAssetInfo.assetPath);
                    }
                }
            }

            context.materials = materials;
        }

        private void CreateCollectScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            var camera = Camera.main;
            if (camera == null)
            {
                throw new Exception("can not found camera.");
            }
            
            camera.orthographic = true;
            camera.transform.position = new Vector3(0, 0, -10);
            context.camera = camera;
        }

        private void Collect()
        {
            context.step = ShaderVariantCollectStep.Prepare;
            EditorApplication.update += Update;
        }

        private void Update()
        {
            var step = context.step;
            if (step == ShaderVariantCollectStep.None)
            {
                return;
            }

            if (step == ShaderVariantCollectStep.Prepare)
            {
                ShaderVariantCollectHelper.ClearCurrentShaderVariantCollection();
                context.step = ShaderVariantCollectStep.Collect;
                return;
            }

            if (step == ShaderVariantCollectStep.Collect)
            {
                CollectShaderVariants();
                context.stopwatch.Restart();
                context.step = ShaderVariantCollectStep.Wait;
                return;
            }

            if (step == ShaderVariantCollectStep.Wait)
            {
                if (context.stopwatch.ElapsedMilliseconds >= ShaderVariantCollectContext.MaxWaitTime)
                {
                    context.UnuseAllSpheres();
                    if (context.collectCount >= context.materials.Count)
                    {
                        context.step = ShaderVariantCollectStep.Complete;
                    }
                    else
                    {
                        context.step = ShaderVariantCollectStep.Collect;
                    }
                }

                return;
            }

            if (step == ShaderVariantCollectStep.Complete)
            {
                context.step = ShaderVariantCollectStep.None;
                ShaderVariantCollectHelper.SaveCurrentShaderVariantCollection(context.settings.savePath);
                context.CollectComplete();
            }
        }

        private void CollectShaderVariants()
        {
            var count = Mathf.Min(context.settings.maxOnceProcessCount, context.materials.Count - context.collectCount);

            var aspect = context.camera.aspect;
            var height = Mathf.CeilToInt(Mathf.Sqrt(count / aspect)) + 1f;
            var width = height * aspect;
            context.camera.orthographicSize = height / 2;

            var endCount = context.collectCount + count;
            var x = 0;
            var y = 0;
            var maxX = (int)width;
            var heightBottom = -height / 2 + 0.5f;
            var widthLeft = -width / 2 + 0.5f;
            for (var i = context.collectCount; i < endCount; i++)
            {
                var sphere = context.RequireSphere();
                sphere.SetActive(true);
                var renderer = sphere.GetComponent<Renderer>();
                renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(context.materials[i]);
                sphere.transform.position = new Vector3(widthLeft + x, heightBottom + y);
                
                x += 1;
                if (x >= maxX)
                {
                    x = 0;
                    y += 1;
                }
            }
            
            context.collectCount = endCount;
        }

        private void EndCollect()
        {
            EditorApplication.update -= Update;
            if (!string.IsNullOrEmpty(context.savedScene))
            {
                EditorSceneManager.OpenScene(context.savedScene, OpenSceneMode.Single);
            }
            
            Log.Debug("Collect Shader Variants Complete!");
        }
    }
}