using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Load_Scene_Level : MonoBehaviour
{
    public string sceneName;

    // ฟังก์ชันตรวจจับการชนสำหรับ 2D
    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. เช็ค Tag ต้องสะกด "Player" (P ตัวใหญ่)
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("กำลังจะวาร์ปไปด่าน: " + sceneName);
            StartCoroutine(LoadSceneGame(sceneName));
        }
    }

    public IEnumerator LoadSceneGame(string sceneName)
    {
        // 2. เริ่มโหลดฉากแบบ Async
        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName);

        // 3. ปล่อยให้มันโหลดและเปลี่ยนฉากอัตโนมัติ (ลบ allowSceneActivation ออก)
        while (!async.isDone)
        {
            float progress = Mathf.Clamp01(async.progress / 0.9f);
            Debug.Log("Loading: " + (progress * 100).ToString("n0") + "%");

            yield return null;
        }
    }
}