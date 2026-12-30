# Diagnostics

| ID | Severity | Description | How to fix |
|---|---|---|---|
| SAN0001 | ❌ Error | `[Bind]` method is not `static partial`, or has an implementation written | Declare the method as `static partial` without an implementation |
| SAN0002 | ❌ Error | Type containing the `[Bind]` method is not declared partial | Declare the containing type as `partial` |
| SAN0003 | ❌ Error | `[Bind]` method has type parameters | Remove the type parameters from the bind method |
| SAN0004 | ❌ Error | `[Bind]` method does not take exactly one supported string collection parameter | Take a single supported string collection parameter |
| SAN0005 | ❌ Error | Type containing the `[Bind]` method is a nested or file-local type | Move the containing type to the top level, and do not declare it `file` |
| SAN0006 | ❌ Error | Values bound to the target do not reach the caller: a struct received by value (without returning it) or by `in`, an `out` parameter, or a target that is not a class, struct, or interface (a nullable struct and a type parameter included) | Receive the struct by `ref`, or return the target |
| SAN0007 | ❌ Error | Bind method returns the target, but the target has no implicit conversion to the return type | Return the target type, or a type it converts to |
| SAN0008 | ❌ Error | Bind method creates the target instance, but the target type is abstract | Use a non-abstract target type |
| SAN0009 | ❌ Error | Bind method creates the target instance, but the target type has no accessible parameterless constructor, or has required members | Add an accessible parameterless constructor (with `[SetsRequiredMembers]` when the type has required members) |
| SAN0010 | ❌ Error | Type given to `[BindConverter]` is not accessible from the class of the bind method, is file-local, or is an open generic type | Make the converter type accessible, or specify a closed type |
| SAN0011 | ⚠️ Warning | Property has no available converter and is silently skipped | Provide a converter, or exclude the property from binding |
| SAN0012 | ⚠️ Warning | Converter type has multiple methods that return the same type (a nullable one included), and the first declared one is used | Leave one accessible method for each type |
| SAN0013 | ❌ Error | Type name differs only in case from another type containing `[Bind]` methods, so the generated file names collide; only the first type (in ordinal order) is generated | Rename one of the types |
