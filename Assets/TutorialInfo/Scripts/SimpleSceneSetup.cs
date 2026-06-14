using UnityEngine;

public class SimpleSceneSetup : MonoBehaviour
{
    // Run once in a new scene to scaffold:
    // 1. Add InputSystem_Actions (Edit > Project Settings > Input System)
    // 2. Create: Ground (BoxCollider2D, Static), Player (PlayerController, Rigidbody2D, SpriteRenderer), Collectible (ClickableCollectible, CircleCollider2D isTrigger)
    // 3. Add GameManager to a Canvas with a TMP text child
    // 4. Set MainCamera as Orthographic, size ~5

    [ContextMenu("Log Setup Reminder")]
    void LogReminder()
    {
        Debug.Log("=== Scene Setup ===\n" +
            "1. Create 'Ground' GameObject with BoxCollider2D (isTrigger=false)\n" +
            "2. Create 'Player':\n" +
            "   - Add PlayerController\n" +
            "   - Add Rigidbody2D (Gravity Scale=2)\n" +
            "   - Add SpriteRenderer (color: blue)\n" +
            "3. Create 'Collectible':\n" +
            "   - Add ClickableCollectible\n" +
            "   - Add CircleCollider2D (isTrigger=true)\n" +
            "   - Add SpriteRenderer (color: green)\n" +
            "4. Add Canvas > TextMeshPro to scene, reference in GameManager\n" +
            "5. Set Camera: Orthographic, Size=5");
    }
}
