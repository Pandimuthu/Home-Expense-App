using MauiApp2.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2.Models
{
    public class Category
    {
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string DocumentName { get; set; }  // Firestore document path for updation
        public string Id => DocumentName?.Split('/').LastOrDefault();
        public bool IsSelected { get; set; }
    }
}
