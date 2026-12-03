using UnityEngine;
using System.Collections;

public class Flash : MonoBehaviour
{
    [SerializeField] private Material Whiteflashmat;
    [SerializeField] private float timefordef = 0.2f;

    private Material defaultmat;
    private SpriteRenderer sp;

    private void Awake(){
        sp = GetComponent<SpriteRenderer>();
        defaultmat = sp.material;
    }

    public float gettimeforede(){ 
        return timefordef;
    }

    public IEnumerator flashrouting(){
        sp.material = Whiteflashmat;
        yield return new WaitForSeconds(timefordef);
        sp.material = defaultmat;
    }
}

