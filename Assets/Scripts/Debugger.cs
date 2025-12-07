using UnityEngine;
using System.Reflection;

public class SerializedFieldDebugger : MonoBehaviour
{
    public void FindAllNullReferences()
    {
        // Find all MonoBehaviours in the current scene
        MonoBehaviour[] allObjects = FindObjectsOfType<MonoBehaviour>();
        
        int nullCount = 0;
        
        foreach (MonoBehaviour obj in allObjects)
        {
            if (obj == null) continue;
            
            // Get all fields from the script
            FieldInfo[] fields = obj.GetType().GetFields(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            
            foreach (FieldInfo field in fields)
            {
                // Check if it has SerializeField attribute
                object[] attributes = field.GetCustomAttributes(typeof(SerializeField), false);
                if (attributes.Length > 0 || field.IsPublic)
                {
                    object value = field.GetValue(obj);
                    
                    // Check if it's a Unity object and null
                    if (value is Object unityObj && unityObj == null)
                    {
                        nullCount++;
                        Debug.LogError(
                            $"NULL REFERENCE FOUND:\n" +
                            $"  GameObject: {obj.gameObject.name}\n" +
                            $"  Script: {obj.GetType().Name}\n" +
                            $"  Field: {field.Name} ({field.FieldType.Name})",
                            obj.gameObject
                        );
                    }
                }
            }
        }
        
        if (nullCount == 0)
            Debug.Log("✓ No null references found!");
        else
            Debug.LogWarning($"⚠ Found {nullCount} null references");
    }
}