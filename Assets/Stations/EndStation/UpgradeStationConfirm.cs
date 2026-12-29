using UnityEngine;

public class UpgradeStationConfirm : MonoBehaviour
{
    public UpgradeStation upgradeStation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        if (GameManager.Instance.mouseOverUI)
        {
            return;
        }

        upgradeStation.ConfirmComplete();
    }

}
