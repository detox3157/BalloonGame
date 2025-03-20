using GameStates.GameState.Mvc.Balloon;
using GameStates.GameState.Mvc.Bubble;
using UnityEditor;
using UnityEngine;

namespace GameStates.GameState.Mvc.Track.Editor
{
    [CustomEditor(typeof(LevelTrackView))]
    public class LevelTrackViewEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var trackView = (LevelTrackView)target;

            if (GUILayout.Button("Locate All Views"))
            {
                Undo.RecordObject(trackView, "Locate All Views");

                trackView.BubbleViews = trackView.transform.GetComponentsInChildren<BubblesView>();
                trackView.BalloonViews = trackView.transform.GetComponentsInChildren<BalloonView>();

                EditorUtility.SetDirty(trackView);
            }
        }
    }
}