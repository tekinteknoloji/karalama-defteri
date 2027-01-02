# Keep generated Java peers and their managed JNI registration intact.
-keep class crc64** { *; }
-keep class com.tekinteknoloji.karalamadefteri.** { *; }
-keep class mono.** { *; }
# The SQLCipher shared library resolves these Java peers by name in JNI_OnLoad.
-keep class net.zetetic.** { *; }
# MAUI SecureStorage enters AndroidX through JNI. Tink also resolves generated
# protobuf fields by name when opening an existing encrypted preferences keyset.
-keep class androidx.security.crypto.** { *; }
-keep class com.google.crypto.tink.** { *; }
