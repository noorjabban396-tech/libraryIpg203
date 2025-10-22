using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG203
{
    class Program
    {
        static void Main(string[] args)
        {
        }
        // ==================================================
        // الواجهة الأساسية للعنصر في المكتبة
        // تم التطوير بواسطة:
        // - جيمي منهل قاروط (Jeme_238787) - C4
        // ==================================================
        public interface IItem
        {
            string GetDetails();
            void DisplayInfo();
        }

        // ==================================================
        // الفئة المجردة الأساسية لتطبيق مبدأ التجريد
        // تم التطوير بواسطة:
        // - ميار خالد كيلاني (Mayar_233506) - C6
        // ==================================================
        public abstract class AbstractItem : IItem
        {
            private string _id;
            private string _title;
            private string _author;

            public string Id => _id;

            public string Title
            {
                get => _title;
                set
                {
                    if (Validator.IsValidTitle(value))
                        _title = value;
                }
            }

            public string Author
            {
                get => _author;
                set
                {
                    if (Validator.IsValidAuthor(value))
                        _author = value;
                }
            }

            public AbstractItem(string id, string title, string author)
            {
                if (!Validator.IsValidId(id))
                    throw new ArgumentException("Invalid ID");

                _id = id;
                Title = title;
                Author = author;
            }

            public abstract string GetCategory();

            public virtual string GetDetails()
            {
                return $"ID: {Id}, Title: {Title}, Author: {Author}, Category: {GetCategory()}";
            }

            public virtual void DisplayInfo()
            {
                Console.WriteLine(GetDetails());
            }
        }



        // ==================================================
        // فئة الكتاب الصوتي - تطبيق مبدأ الوراثة وتعدد الأشكال
        // تم التطوير بواسطة:
        // - محمد عدنان هلال (mohammad_275460) - C4
        // ==================================================
        public class Audiobook : AbstractItem
        {
            public Audiobook(string id, string title, string author)
                : base(id, title, author) { }

            public override string GetCategory() => "Audiobook";

            public override string GetDetails()
            {
                return base.GetDetails() + " (Audio Format)";
            }
        }



        // ==================================================
        // فئة الكتاب - تطبيق مبدأ الوراثة وتعدد الأشكال
        // تم التطوير بواسطة:
        // - ميناس رامز الدّي (Menas_253474) - C4
        // ==================================================
        public class Book : AbstractItem
        {
            public Book(string id, string title, string author)
                : base(id, title, author) { }

            public override string GetCategory() => "Book";

            public override string GetDetails()
            {
                return base.GetDetails() + " (Physical Copy)";
            }
        }
        // ==================================================
        // فئة المجلة - تطبيق مبدأ الوراثة وتعدد الأشكال
        // تم التطوير بواسطة:
        // - محمد نور أحمد الجبّان (Muhmad_noor_187851) - C4
        // ==================================================
        public class Magazine : AbstractItem
        {
            public Magazine(string id, string title, string author)
                : base(id, title, author) { }

            public override string GetCategory() => "Magazine";

            public override string GetDetails()
            {
                return base.GetDetails() + " (Periodical)";
            }
        }

        // ==================================================
        // فئة ساكنة للتحقق من صحة البيانات
        // تم التطوير بواسطة:
        // - جيمي منهل قاروط (Jeme_238787) - C4
        // ==================================================
        public static class Validator
        {
            public static bool IsValidTitle(string title)
            {
                return !string.IsNullOrWhiteSpace(title) && title.Length >= 3;
            }

            public static bool IsValidAuthor(string author)
            {
                return !string.IsNullOrWhiteSpace(author);
            }

            public static bool IsValidId(string id)
            {
                return !string.IsNullOrWhiteSpace(id) && id.Length >= 3;
            }
        }

            
    }
}
