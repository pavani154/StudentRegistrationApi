using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentRegistrationApi.Models
{

    [Table("StudentInfo")]
    public class StudentInfo
    {


        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string gender { get; set; }
        public string emil { get; set; }

        public string course { get; set; }

        public string department { get; set; }

    }
}

