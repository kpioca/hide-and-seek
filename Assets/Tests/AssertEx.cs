namespace Tests
{
    using NUnit.Framework;
    using UnityEngine;

    public static class AssertEx
    {
        public static void AreEqual(Vector3 expected, Vector3 actual, float tolerance = 0.0001f)
        {
            Assert.That(Vector3.Distance(expected, actual), Is.LessThan(tolerance));
        }

        public static void AreEqual(Quaternion expected, Quaternion actual, float tolerance = 0.0001f)
        {
            Assert.That(Quaternion.Angle(expected, actual), Is.LessThan(tolerance));
        }
    }
}