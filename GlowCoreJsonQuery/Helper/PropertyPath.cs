using System;
using System.Collections.Generic;
using System.Text;

namespace GlowCoreJsonQuery.Helper
{
    public class PropertyPath
    {
        private readonly string head;
        private readonly PropertyPath tail;

        public string Head
        {
            get => head;
        }

        public PropertyPath Tail
        {
            get => tail;
        }

        public static PropertyPath Of(string path)
        {
            if (path == null)
            {
                return null;
            }

            if (path.Contains("."))
            {
                int index = path.IndexOf(".");
                string head = path.Substring(0, index);
                string tail = path.Substring(index + 1);
                return new PropertyPath(head, tail);
            }
            else
            {
                return new PropertyPath(path, null);
            }
        }

        private PropertyPath(string head, string tail)
        {
            this.head = head;
            this.tail = PropertyPath.Of(tail);
        }

        public string Join()
        {
            PropertyPath path = this;
            List<string> heads = new List<string>();
            do
            {
                heads.Add(path.Head);
                path = path.Tail;
            }
            while (path != null);

            return string.Join(".", heads);
        }
    }
}
