using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class AttackButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    #region Events
    public delegate void updatescore();
    public event updatescore EUpdateScore;

    #endregion


    private SwipeDetection swipeDetection;
    public Board board;
    public Projectile ProjPrefab;
    public Health health;
    private int atkTotal;
    private int cooldown;
    public int healAmount;
    public int coolThresh;
    private AudioSource attackSound;
    private int attackMult;

    private void Awake()
    {
        swipeDetection = FindAnyObjectByType<SwipeDetection>();
        board = FindAnyObjectByType<Board>();
        cooldown = 0;
        attackSound = GetComponent<AudioSource>();
        attackMult = PlayerPrefs.GetInt("atk");
    }

    private void Start()
    {
        attackMult = (attackMult * 1) + 1;
        if (attackMult < 1) attackMult = 1;
    }

    public int GetCooldown() 
    {


        return cooldown;
    
    }

    /// <summary>
    /// subscribes to events from swipe detection
    /// </summary>
    private void OnEnable()
    {
        swipeDetection.EAtkButton += Atk;
        swipeDetection.ECoolDown += CoolDown;
    }

    private void Atk() 
    {


        if (cooldown >= coolThresh)
        {

            atkTotal = 0;
            /* for (int i = 0; i < board.tiles.Count; i++)
             {
              atkTotal = atkTotal +board.tiles[i].number;

             }*/
            atkTotal = board.ScoreCalc() + attackMult;
            healAmount = atkTotal / 4;
            attackSound.Play();
            Debug.Log(atkTotal);

            board.ClearBoard();
            board.CreateTile();
            Projectile proj = Instantiate(ProjPrefab, transform);
            proj.SetDamage(atkTotal);
            health.currhealth += healAmount; // Heal health according to damage dealt
            if (health.currhealth > health.maxhealth) health.currhealth = health.maxhealth;
            cooldown = 0;
        }
        EUpdateScore();
    }


    private int CoolDown() {

        return cooldown++;
    
    
    }

   
  
}

