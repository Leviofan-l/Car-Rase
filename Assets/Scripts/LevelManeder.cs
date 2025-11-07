using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManeder : MonoBehaviour
{
    [SerializeField] private GameObject obj;
    [SerializeField] private int m_PointText;
    [SerializeField] private Scene Level;
    [SerializeField] private int m_NeedPoints ;

    
    /// <summary>
    /// ѕопытка активации ответвленного уровн€.
    /// јктиваци€ требует очков и выполнени€ прошлого уровн€.
    /// </summary>
    public void TryActivate()
    {
        gameObject.SetActive(this);

        if (m_NeedPoints > m_PointText)
        {
            obj.SetActive(true);
        }
        else
        {
            obj.SetActive(false);

        }
    }
}
   
