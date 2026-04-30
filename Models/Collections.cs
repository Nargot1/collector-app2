using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace collector_app.Models
{
    public class Collections
    {
        public ObservableCollection<Collection> Items { get; set; } = new ObservableCollection<Collection>();
    }
}
