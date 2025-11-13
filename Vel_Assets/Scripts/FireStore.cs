using Firebase.Extensions;
using Firebase.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Firestore : MonoBehaviour
{
    private FirebaseFirestore db;

    void Start()
    {
        db = FirebaseFirestore.DefaultInstance;
        Debug.Log("Firestore initialized successfully");
    }

    /// <summary>
    /// Saves the player's name and survival time to Firestore.
    /// </summary>
    public async Task AddDataToCollection()
    {
        if (db == null)
        {
            Debug.LogError("Firestore is not initialized.");
            return;
        }

        // Get player data from PlayerPrefs
        string playerName = PlayerPrefs.GetString("PlayerName", "NoName");
        float survivalTime = PlayerPrefs.GetFloat("SurvivalTime", 0f);

        // Create a new unique document in the "highscores" collection
        DocumentReference docRef = db.Collection("highscores").Document();

        Dictionary<string, object> playerScore = new Dictionary<string, object>
        {
            { "Name", playerName },
            { "SurvivalTime", survivalTime },
            { "Date", Timestamp.GetCurrentTimestamp() } // Save the current date/time
        };

        try
        {
            await docRef.SetAsync(playerScore);
            Debug.Log($"Data saved to Firestore: {playerName} - {survivalTime:F2} s");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving to Firestore: {e.Message}");
        }
    }

    public async Task ReadAllData()
    {
        CollectionReference highscoresRef = db.Collection("highscores");
        QuerySnapshot snapshot = await highscoresRef.GetSnapshotAsync();

        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            Debug.Log($"Document: {document.Id}");
            Dictionary<string, object> userData = document.ToDictionary();

            if (userData.TryGetValue("Name", out var name))
                Debug.Log($"Name: {name}");

            if (userData.TryGetValue("SurvivalTime", out var score))
                Debug.Log($"Time: {score}");
        }

        Debug.Log("Finished reading Firestore data.");
    }

    public async Task ReadOneDocument(string documentId)
    {
        DocumentReference docRef = db.Collection("highscores").Document(documentId);
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

        if (snapshot.Exists)
        {
            Debug.Log($"Document: {snapshot.Id}");
            Dictionary<string, object> userData = snapshot.ToDictionary();

            if (userData.TryGetValue("Name", out var name))
                Debug.Log($"Name: {name}");

            if (userData.TryGetValue("SurvivalTime", out var score))
                Debug.Log($"Time: {score}");
        }
        else
        {
            Debug.LogWarning("The requested document was not found.");
        }
    }
}
