using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject popupPrefab;
    public Transform canvasTransform; //어느 위치에서 팝업을 생성할지
    public string TitleText; //팝업 제목
    public string ContentText; // 팝업 내용

    public void OpenNoticePopup()
    {
        GameObject newPopup = Instantiate(popupPrefab, canvasTransform); //생성한 팝업변수
        Popup popupScript = newPopup.GetComponent<Popup>();// 팝업 스크립트 변수

        popupScript.SetContent(this.TitleText, this.ContentText);// 팝업 내용 설정
    }
}