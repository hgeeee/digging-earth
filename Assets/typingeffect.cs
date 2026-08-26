using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class typingeffect : MonoBehaviour
{
    // 변수 선언
    public Text tx;                     // 텍스트 변수
    private string m_text = "Title";
    // 코루틴 실행
    void Start()
    {
        StartCoroutine(_typing());
    }

    // 엔딩 컷 타이핑 효과
    IEnumerator _typing()
    {
        //yield return new WaitForSeconds(0);         // 0초만큼 잠시 멈춤
        for (int i = 5; i <= m_text.Length; i++)     // 텍스트 글자 수 만큼 타이핑
        {
            tx.text = m_text.Substring(0, i);        // 첫 번째 텍스트를 i 수만큼씩 타이핑

            yield return new WaitForSeconds(0.001f); // 타이핑 효과 속도
            
            if (i > 40)
            {
                Destroy(gameObject, 5000f);           
            }

        }
        
    }
}