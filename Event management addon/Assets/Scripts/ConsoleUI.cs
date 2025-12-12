using UnityEngine;
using System.Collections.Generic;

public class DebugConsoleDisplay : MonoBehaviour
{
    private List<string> logMessages = new List<string>();
    private Vector2 scrollPosition;

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string logString, string stackTrace, LogType type)
    {
        logMessages.Add(logString);
        if (logMessages.Count > 20) // Limit the number of messages displayed
        {
            logMessages.RemoveAt(0);
        }
    }

    void OnGUI()
    {
        // Begin a scrollable area at position (10, 10) with width 300 and height 200
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));

        // Begin a scroll view
        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        // Display each log message
        foreach (string message in logMessages)
        {
            GUILayout.Label(message);
        }

        // End the scroll view and area
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }
}