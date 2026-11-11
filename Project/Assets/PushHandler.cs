using UnityEngine;
using Fusion;

public class PushHandler : NetworkBehaviour
{
   public void RequestAuthority() 
    {
        if (!Object.HasStateAuthority)
        {
            Object.RequestStateAuthority();
        }
    }

}
