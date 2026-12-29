using UnityEngine;

public class PortalLink
{
    public Portal entrance;
    public Portal exit;

    public PortalLink(Portal a, Portal b)
    {
        entrance = a;
        exit = b;
    }

}
