using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

///<summary>
///
///</summary>

public class HeadTirgger : MonoBehaviour
{
    public SNK snk;
    public Muchfood muchfood;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Food")
        {

            Destroy(other.gameObject);
            muchfood.Creat();
            snk.Addbody();
        }
        if (other.gameObject.tag == "Wall")
        {
            Time.timeScale = 0f;//停止运行
            Debug.LogWarning("正在重新加载游戏");
            StartCoroutine(ReStart(2f));
        }
    }
    IEnumerator ReStart(float time)
    {
        yield return new WaitForSecondsRealtime(time);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);//重新加载
    }
}

