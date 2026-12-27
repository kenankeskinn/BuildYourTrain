using System;
using UnityEditor;
using UnityEngine;

namespace BuildYourTrain.Editor
{
    public sealed class ModelImportSettings : AssetPostprocessor
    {
        private const string ArtFolder = "Assets/_ProjectMain_/Art";
        private const string ModelFolder = ArtFolder + "/Models";
        private const string PalettePath = ArtFolder + "/Textures/Palette.png";
        private const string MaterialFolderName = "Materials";
        private const string MaterialFolder = ArtFolder + "/" + MaterialFolderName;
        private const string MaterialPath = MaterialFolder + "/Palette.mat";
        private const string ShaderName = "Universal Render Pipeline/Lit";
        private const string SourceMaterialName = "Palette";

        private void OnPreprocessTexture()
        {
            if (assetPath != PalettePath) return;

            var importer = (TextureImporter)assetImporter;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }

        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(ModelFolder, StringComparison.Ordinal)) return;

            var importer = (ModelImporter)assetImporter;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importCameras = false;
            importer.importLights = false;

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material)
            {
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), SourceMaterialName), material);
            }
        }

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (Array.IndexOf(imported, PalettePath) >= 0)
            {
                EditorApplication.delayCall += CreateSharedMaterial;
            }
        }

        [InitializeOnLoadMethod]
        private static void ScheduleMaterialSetup()
        {
            EditorApplication.delayCall += CreateSharedMaterial;
        }

        private static void CreateSharedMaterial()
        {
            if (AssetDatabase.LoadAssetAtPath<Material>(MaterialPath)) return;
            if (!AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath)) return;

            var shader = Shader.Find(ShaderName);
            if (!shader) return;

            AssetDatabase.ImportAsset(PalettePath, ImportAssetOptions.ForceUpdate);

            if (!AssetDatabase.IsValidFolder(MaterialFolder))
            {
                AssetDatabase.CreateFolder(ArtFolder, MaterialFolderName);
            }

            var material = new Material(shader) { enableInstancing = true };
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath));
            material.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(material, MaterialPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(ModelFolder, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }
    }
}
