# 내 게임에 몇개의 장면이 있으면 좋을까?

타이틀 : 게임 시작, 설정, 게임 종료
일시정지 : 게임 재개, 설정, 게임 종료
설정 : 조작 키 변경
게임 : feild가 있어야 하고, 골드 수집 (고강화무기판매, 사냥, 보스레이드, 낚시, 벌목)
강화 : 성공하면 +1, 실패하면 파괴, 강화비용은 없음, 고강화일수록 가치가 가파르게 상승
상점 : 특정 공간에 들어가면 상점창 오픈, 여러가지 무기들과 포션이나 강화에 도움되는 소모품들을 팔고있음


//SRP
class SceneManager
{
    Scene 현재;
    Scene 다음;

    현재 실행 중인 씬을 다음 씬으로 변경하라 기능 <- 함수 '이름? 반환?'
}

abstract clsss Scene
{
    Enter() / Updata() / Exit()
}

class titleScene : 타이틀은 엔터할때 뭐해야할까 뭘 갱신해야하고 뭘 나갈때 해야 하는가?
{
    public override Enter(){ // }
}

class FieldScene

class BattelScene