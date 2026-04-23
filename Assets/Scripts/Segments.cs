using System.Collections.Generic;
using UnityEngine;

public class Segments : MonoBehaviour
{
    [SerializeField] private Transform points;
    [SerializeField] private GameObject redSpidey;
    [SerializeField] private GameObject greenSpidey;
    [SerializeField] private GameObject blueSpidey;
    [HideInInspector] public Slot[] slots;
    public List<Slot> pendingSlots;

    public Slot[] redCircle;

    private void Awake()
    {
        slots = new Slot[points.transform.childCount];

        for (int i = 0; i < slots.Length; i++)
            slots[i] = points.transform.GetChild(i).GetComponent<Slot>();

        // SuffleSpideys();

        SpawnSpideys();
        redCircle = new Slot[4];
    }

    private void SpawnSpideys()
    {
        pendingSlots.AddRange(slots);

        for (int i = 0; i < 4; i++)
        {
            int rand = Random.Range(0, pendingSlots.Count);

            GameObject spider = Instantiate(redSpidey, pendingSlots[rand].transform);
            pendingSlots[rand].spidey = spider;
            spider.transform.SetParent(pendingSlots[rand].transform);

            pendingSlots.RemoveAt(rand);
        }

        for (int i = 0; i < 12; i++)
        {
            int rand = Random.Range(0, pendingSlots.Count);

            GameObject spider = Instantiate(greenSpidey, pendingSlots[rand].transform);
            pendingSlots[rand].spidey = spider;
            spider.transform.SetParent(pendingSlots[rand].transform);

            pendingSlots.RemoveAt(rand);
        }

        for (int i = 0; i < 12; i++)
        {
            int rand = Random.Range(0, pendingSlots.Count);

            GameObject spider = Instantiate(blueSpidey, pendingSlots[rand].transform);
            pendingSlots[rand].spidey = spider;
            spider.transform.SetParent(pendingSlots[rand].transform);

            pendingSlots.RemoveAt(rand);
        }
    }

    /// <summary>
    /// OPTIONAL FEATURE
    /// </summary>
    private void SuffleSpideys()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            int rand = Random.Range(0, slots.Length);
            print(rand);
            GameObject temp;

            temp = slots[i].GetComponent<Slot>().spidey;
            slots[i].GetComponent<Slot>().spidey = slots[rand].GetComponent<Slot>().spidey;
            slots[i].GetComponent<Slot>().spidey.transform.SetParent(slots[i].transform);
            slots[i].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[i].transform;

            slots[rand].GetComponent<Slot>().spidey = temp;
            slots[rand].GetComponent<Slot>().spidey.transform.SetParent(slots[rand].transform);
            slots[rand].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[rand].transform;
        }
    }
}





