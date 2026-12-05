UnityEditor.AssetDatabase.ImportAsset("Assets/_Project/Scripts/UI/HudBars.cs", UnityEditor.ImportAssetOptions.ForceUpdate);
UnityEditor.AssetDatabase.ImportAsset("Assets/_Project/Scripts/UI/InventoryPanel.cs", UnityEditor.ImportAssetOptions.ForceUpdate);
UnityEditor.AssetDatabase.Refresh();
UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
return "UI scripts refresh requested";
