using System.ComponentModel;
using System.IO.Packaging;

namespace EmploymentBureau
{
    public class Jobs
    {
        public string organization;
        public string vacancy;
        public string qualification;
        public float salary;
        public float place;
        public float experience;
        public bool socialInsurance;
        public int vacationDuration;

        public string Organization { get { return organization; } set { organization = value; } }
        public string Vacancy { get { return vacancy; } set { vacancy = value; } }
        public string Qualification { get { return qualification; } set { qualification = value; } }
        public float Salary { get { return salary; } set { salary = value; } }
        public float Place { get { return place; } set { place = value; } }
        public float Experience { get { return experience; } set { experience = value; } }
        public bool SocialInsurance { get { return socialInsurance; } set { socialInsurance = value; } }
        public int VacationDuration { get { return vacationDuration; } set { vacationDuration = value; } }

    }
}
