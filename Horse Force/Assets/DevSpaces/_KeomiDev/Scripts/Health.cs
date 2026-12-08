using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Health : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created



    #region Events

    public delegate void Playerdied();

    public event Playerdied EPlayerDied;

    #endregion

    #region Vars
    [SerializeField]
    public int maxhealth;
    public int currhealth { get;  set; }
    private int healthMult;
    private int defMult; 

    #endregion
    public DamageFlash damageFlash;

    private void Awake()
    {
        healthMult = PlayerPrefs.GetInt("health");
        defMult = PlayerPrefs.GetInt("def");
    }
    void Start()
    {
        maxhealth = maxhealth + (healthMult * 20);
        currhealth = maxhealth;
    }

    // Update is called once per frame
    void Update()
    {
       
    }




    public void TakeDamage(int damageAmount)
    {
        defMult = defMult * 2;
        if (defMult < 1) defMult = 1;
        damageAmount = damageAmount / defMult;
        if (damageAmount < 1) damageAmount = 1;
        currhealth -= damageAmount;
        Debug.Log("Player took damage! Current health: " + currhealth);
        if (damageFlash != null )
        {
            damageFlash.TriggerFlash();
        }

        if (currhealth <= 0)
        {
            if (gameObject.CompareTag("Player"))
            {
                EPlayerDied();
            }
        }
    }


}
