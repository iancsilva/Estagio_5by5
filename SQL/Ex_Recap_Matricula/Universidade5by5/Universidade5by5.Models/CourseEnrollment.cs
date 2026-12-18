using System;
using System.Collections.Generic;
using System.Text;

namespace Universidade5by5.Models
{
    public class CourseEnrollment
    {

        public int? ID { get; set; }
        public int Absences { get; set; }
        public float? Score1 { get; set; }
        public float? Score2 { get; set; }
        public float? Sub { get; set; }
        public float? Final_average { get; set; }
	    public string? Situation { get; set; }
	    public string FK_Discipline { get; set; }
	    public int FK_Registration { get; set; }
	    public string? Situation_Registration { get; set; }

        public CourseEnrollment(int absences, float? score1, float? score2, float? sub, float? final_average, string fk_discipline, int fk_registration, string? situation = null, string? situation_registration = null, int? id = null)
        {
            ID = id;
            Absences = absences;
            Score1 = score1;
            Score2 = score2;
            Sub = sub;
            Final_average = final_average;
            Situation = situation;
            FK_Discipline = fk_discipline;
            FK_Registration = fk_registration;
            Situation_Registration = situation_registration;
        }
    }
}
