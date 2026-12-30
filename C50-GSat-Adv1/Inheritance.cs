using System;

namespace C50_GSat_Adv1
{
    #region Q19

    // Q19: How can you inherit from a generic class?

    // There are two ways to inherit from a generic class:
    // 1. By specifying a fixed data type.
    // 2. By keeping the derived class generic.

    // Method 1: Fixed Data Type

    public class IntContainer : Container<int>
    {
    }

    // Method 2: Generic Derived Class

    public class CustomContainer<T> : Container<T>
    {
    }

    #endregion
}