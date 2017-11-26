#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CityGenerator))]
public class CityGeneratorInspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CityGenerator myTarget = (CityGenerator)target;

        if (GUILayout.Button("Re-build"))
        {
            myTarget.GenerateCity();
        }
    }
}
#endif
