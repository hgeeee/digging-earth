using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class I_typing : MonoBehaviour
{
    // 변수 선언
    public Text tx;                     // 텍스트 변수
    private string m_text_0 = "1234568910";
    private string m_text_1 = "1112131415167181920";
    // 코루틴 실행
    void Start()
    {
        StartCoroutine(i_typing());
    }

    // 엔딩 컷 타이핑 효과
    IEnumerator i_typing()
    {
        //yield return new WaitForSeconds(0);         // 0초만큼 잠시 멈춤
        for (int i = 1; i <= m_text_0.Length; i++)     // 텍스트 글자 수 만큼 타이핑
        {
            tx.text = m_text_0.Substring(0, i);        // 첫 번째 텍스트를 i 수만큼씩 타이핑

            yield return new WaitForSeconds(0.0001f); // 타이핑 효과 속도
            
            if (i > 11)
            {
                Destroy(gameObject, 5f);           
            }

        }
        yield return new WaitForSeconds(2);
        for (int i = 1; i <= m_text_1.Length; i++)     // 텍스트 글자 수 만큼 타이핑
        {
            tx.text = m_text_1.Substring(0, i);        // 첫 번째 텍스트를 i 수만큼씩 타이핑

            yield return new WaitForSeconds(0.0001f); // 타이핑 효과 속도
            
            if (i > 11)
            {
                Destroy(gameObject, 5f);           
            }

        }
        
    }
}
