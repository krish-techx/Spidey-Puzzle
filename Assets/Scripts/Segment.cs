using UnityEngine;

public class Segment : MonoBehaviour
{
    [SerializeField] private int i;
    [SerializeField] private int j;
    [SerializeField] private int k;
    [SerializeField] private int l;
    [SerializeField] private int m = -1;
    [SerializeField] private GameObject refresh;
    Slot[] slots;

    private void Start()
    {
        refresh.SetActive(false);
        slots = GetComponentInParent<Segments>().slots;
    }

    private void OnMouseOver()
    {
        refresh.SetActive(true);
    }

    private void OnMouseExit()
    {
        refresh.SetActive(false);
    }

    private void OnMouseDown()
    {
        if (m < 0)
        {
            GameObject temp;
            temp = slots[i].GetComponent<Slot>().spidey;

            slots[i].GetComponent<Slot>().spidey = slots[j].GetComponent<Slot>().spidey;
            slots[i].GetComponent<Slot>().spidey.transform.SetParent(slots[i].transform);
            slots[i].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[i].transform;


            slots[j].GetComponent<Slot>().spidey = slots[k].GetComponent<Slot>().spidey;
            slots[j].GetComponent<Slot>().spidey.transform.SetParent(slots[j].transform);
            slots[j].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[j].transform;


            slots[k].GetComponent<Slot>().spidey = slots[l].GetComponent<Slot>().spidey;
            slots[k].GetComponent<Slot>().spidey.transform.SetParent(slots[k].transform);
            slots[k].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[k].transform;


            slots[l].GetComponent<Slot>().spidey = temp;
            slots[l].GetComponent<Slot>().spidey.transform.SetParent(slots[l].transform);
            slots[l].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[l].transform;
        }
        else
        {
            GameObject temp;
            temp = slots[i].GetComponent<Slot>().spidey;

            slots[i].GetComponent<Slot>().spidey = slots[j].GetComponent<Slot>().spidey;
            slots[i].GetComponent<Slot>().spidey.transform.SetParent(slots[i].transform);
            slots[i].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[i].transform;


            slots[j].GetComponent<Slot>().spidey = slots[k].GetComponent<Slot>().spidey;
            slots[j].GetComponent<Slot>().spidey.transform.SetParent(slots[j].transform);
            slots[j].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[j].transform;


            slots[k].GetComponent<Slot>().spidey = slots[l].GetComponent<Slot>().spidey;
            slots[k].GetComponent<Slot>().spidey.transform.SetParent(slots[k].transform);
            slots[k].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[k].transform;


            slots[l].GetComponent<Slot>().spidey = slots[m].GetComponent<Slot>().spidey;
            slots[l].GetComponent<Slot>().spidey.transform.SetParent(slots[l].transform);
            slots[l].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[l].transform;

            slots[m].GetComponent<Slot>().spidey = temp;
            slots[m].GetComponent<Slot>().spidey.transform.SetParent(slots[m].transform);
            slots[m].GetComponent<Slot>().spidey.GetComponent<Spidey>().target = slots[m].transform;
        }
    }
}

