using System;

namespace C50_GSat_Adv1
{
    public static class DefaultValues
    {
        #region Q13

        // Q13: What does the 'default' keyword do in generics?

        // The default keyword returns the default value
        // of a generic type T.

        // Examples:
        // int    -> 0
        // double -> 0.0
        // bool   -> false
        // string -> null

        public static T? GetDefault<T>()
        {
            return default(T);
        }

        #endregion
    }
}