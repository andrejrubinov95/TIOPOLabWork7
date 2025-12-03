using NUnit.Framework;
using LabWork7;

namespace LabWork7.Tests
{
    [TestFixture]
    public class LinkedIntSetTests
    {
        [Test]
        public void NewSet_IsEmpty()
        {
            var set = new LinkedIntSet();

            Assert.IsTrue(set.IsEmpty);
            Assert.AreEqual(0, set.Count);
            CollectionAssert.IsEmpty(set.ToArray());
        }

        [Test]
        public void Add_FirstElement_ChangesStateToNonEmpty()
        {
            var set = new LinkedIntSet();

            bool added = set.Add(10);

            Assert.IsTrue(added);
            Assert.IsFalse(set.IsEmpty);
            Assert.AreEqual(1, set.Count);
            Assert.IsTrue(set.Contains(10));
        }

        [Test]
        public void Add_ManyElements_KeepsSortedAndWithoutDuplicates()
        {
            var set = new LinkedIntSet();

            set.Add(3);
            set.Add(1);
            set.Add(2);
            set.Add(2); // дубликат

            Assert.AreEqual(3, set.Count);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, set.ToArray());
        }

        [Test]
        public void Add_DuplicateElement_DoesNotChangeSet()
        {
            var set = new LinkedIntSet();
            set.Add(5);

            bool added = set.Add(5);

            Assert.IsFalse(added);
            Assert.AreEqual(1, set.Count);
            CollectionAssert.AreEqual(new[] { 5 }, set.ToArray());
        }

        [Test]
        public void Remove_FromSingleElementSet_MakesItEmpty()
        {
            var set = new LinkedIntSet();
            set.Add(7);

            bool removed = set.Remove(7);

            Assert.IsTrue(removed);
            Assert.IsTrue(set.IsEmpty);
            Assert.AreEqual(0, set.Count);
        }

        [Test]
        public void Remove_ExistingElementFromMultiElementSet()
        {
            var set = new LinkedIntSet();
            set.Add(1);
            set.Add(3);
            set.Add(5);

            bool removed = set.Remove(3);

            Assert.IsTrue(removed);
            Assert.AreEqual(2, set.Count);
            Assert.IsFalse(set.Contains(3));
            CollectionAssert.AreEqual(new[] { 1, 5 }, set.ToArray());
        }

        [Test]
        public void Remove_NotExistingElement_DoesNothing()
        {
            var set = new LinkedIntSet();
            set.Add(1);
            set.Add(4);

            bool removed = set.Remove(2);

            Assert.IsFalse(removed);
            Assert.AreEqual(2, set.Count);
            CollectionAssert.AreEqual(new[] { 1, 4 }, set.ToArray());
        }

        [Test]
        public void Clear_RemovesAllElements()
        {
            var set = new LinkedIntSet();
            set.Add(1);
            set.Add(2);
            set.Add(3);

            set.Clear();

            Assert.IsTrue(set.IsEmpty);
            Assert.AreEqual(0, set.Count);
            CollectionAssert.IsEmpty(set.ToArray());
        }
    }
}
