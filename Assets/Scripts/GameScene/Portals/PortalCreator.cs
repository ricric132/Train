using UnityEngine;

public class PortalCreator : MonoBehaviour
{
    public GameObject portalPrefab;

    public PortalLink CreatePortalLink()
    {
        Portal entrance = Instantiate(portalPrefab).GetComponent<Portal>();
        Portal exit = Instantiate(portalPrefab).GetComponent<Portal>();
        PortalLink link = new PortalLink(entrance, exit);
        return link;
    }
}
