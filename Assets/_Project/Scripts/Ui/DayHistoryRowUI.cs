using UnityEngine;
using TMPro;
using _Project.Scripts.Data;

namespace _Project.Scripts.Ui
{
    public class DayHistoryRowUI : MonoBehaviour
    {
        [Header("Text Components")]
        [SerializeField] private TextMeshProUGUI txtDay;
        [SerializeField] private TextMeshProUGUI txtJobs;
        [SerializeField] private TextMeshProUGUI txtRevenue;
        [SerializeField] private TextMeshProUGUI txtRating;

        public void SetData(Player_DayHistory record)
        {
            if (txtDay != null) txtDay.text = $"Ngày {record.dayIndex}";
            if (txtJobs != null) txtJobs.text = record.jobsCompleted.ToString();
            if (txtRevenue != null) txtRevenue.text = $"${record.revenue}";
            if (txtRating != null) txtRating.text = record.averageRating.ToString("0.0");
        }

        public void SetData(int day, int jobs, int revenue, float rating)
        {
            SetData(new Player_DayHistory(day, jobs, revenue, rating));
        }
    }
}
