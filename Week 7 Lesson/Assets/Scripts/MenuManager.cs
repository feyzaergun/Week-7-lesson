using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arasý geçiþ için bu þart

public class MenuManager : MonoBehaviour
{
    // Butona týklandýðýnda bu fonksiyon çalýþacak
    public void StartGame()
    {
        // "GameScene" yazan yerin, oluþturacaðýmýz diðer sahnenin adýyla BÝREBÝR ayný olmasý gerekiyor.
        SceneManager.LoadScene("GameScene");
    }
}