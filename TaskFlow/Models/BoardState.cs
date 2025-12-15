using System.Collections.Generic;
using System.Runtime.Serialization;

namespace TaskFlow.Models
{
    [DataContract]
    public class BoardState
    {
        [DataMember]
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
