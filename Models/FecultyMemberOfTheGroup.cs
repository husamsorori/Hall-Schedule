using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace hall_schuiling.Models
{
	public class FecultyMemberOfTheGroup
    {
        public int Id { get; set; }

		public FacultyMember? FacultyMember { get; set; }
        //[ForeignKey("FacultyMemberId")]
        public int FacultyMemberId { get; set; }

		
		public Group? Group { get; set; }
        //[ForeignKey("GroupId")]
        public int GroupId { get; set; }
	}
}

