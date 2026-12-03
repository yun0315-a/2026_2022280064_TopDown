using UnityEngine;

public class StationHallEntry : MonoBehaviour
{
    [SerializeField] private PoliceStationTour tour;
    [SerializeField] private string routeId;

    public void BeginGuide() => tour.BeginUpperHall(routeId);
}
