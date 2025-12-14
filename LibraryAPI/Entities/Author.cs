using System;
using System.Collections.Generic;

namespace LibraryApi.Entities
{
    public class Author
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int BirthYear { get; set; }

    }
}
