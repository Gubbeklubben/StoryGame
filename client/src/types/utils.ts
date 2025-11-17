/**
 * Removes `null` from all property types in an object,
 * while preserving optional properties and allowing `undefined`.
 * Useful for converting nullable DTO fields into non-nullable ones.
 *
 * Example:
 *   { name?: string | null } → { name?: string }
 */

export type NonNull<T> = {
    [K in keyof T]: Exclude<T[K], null>;
};

/**
 * Combines `Partial` with `NonNull`, producing a type where all fields
 * are optional but cannot contain `null`.
 *
 * Useful for DTO update shapes where `undefined` means “omit”,
 * but `null` should not be permitted.
 */
export type NonNullPartial<T> = Partial<NonNull<T>>;