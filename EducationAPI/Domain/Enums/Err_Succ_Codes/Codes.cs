namespace Domain.Enums
{
    public enum AppMessageCodes
    {
        // System & Validation
        VALIDATION_ERROR,
        DATABASE_ERROR,
        UNAUTHORIZED,
        FORBIDDEN,
        NOT_FOUND,

        // Auth & Profile Success
        REGISTER_SUCCESS,
        LOGIN_SUCCESS,
        REFRESH_TOKEN_SUCCESS,
        FORGOT_PASSWORD_EMAIL_SENT,
        PASSWORD_RESET_SUCCESS,
        PASSWORD_CHANGED_SUCCESS,
        ME_SUCCESS,
        PROFILE_IMAGE_UPDATED,
        PROFILE_UPDATED,
        PROFILE_IMAGE_DELETED,
        ACCOUNT_DELETED,

        // Auth & Profile Errors
        INVALID_CREDENTIALS,
        EMAIL_ALREADY_REGISTERED,
        INVALID_TOKEN,
        TOKEN_EXPIRED,
        TOKEN_REVOKED,
        INVALID_REFRESH_TOKEN,
        REFRESH_TOKEN_EXPIRED,
        REFRESH_TOKEN_REVOKED,
        USER_NOT_FOUND,
        FAILED_TO_CREATE_USER,
        PASSWORD_RESET_FAILED,
        PASSWORD_CHANGE_FAILED,
        USERNAME_ALREADY_TAKEN,

        // Catalog & Courses Success
        COURSE_CREATED,
        COURSE_UPDATED,
        COURSE_RETRIEVED,
        COURSES_RETRIEVED,
        COURSE_DEACTIVATED,
        LESSON_ADDED,
        LESSON_UPDATED,

        // Catalog & Courses Errors
        COURSE_NOT_FOUND,
        LESSON_NOT_FOUND,
        INVALID_PRICE,
        INVALID_DURATION,
        LESSON_ORDER_INVALID,

        // File/Cloudinary Services
        UPLOAD_SUCCESS,
        UPLOAD_FAILED,
        UPDATE_SUCCESS,
        FILE_REQUIRED,

        // Shopping Cart Success
        CART_RETRIEVED,
        CART_ITEM_ADDED,
        CART_ITEM_REMOVED,
        CART_CLEARED,

        // Shopping Cart Errors
        CART_NOT_FOUND,
        CART_ITEM_NOT_FOUND,
        COURSE_ALREADY_IN_CART,
        COURSE_ALREADY_ENROLLED,
        COURSE_INACTIVE_OR_NOT_FOUND,

        // Orders & Checkout Success
        CHECKOUT_SUCCESS,
        ORDER_RETRIEVED,
        ORDERS_RETRIEVED,

        // Orders & Checkout Errors
        CART_IS_EMPTY,
        ORDER_NOT_FOUND,
        ACCESS_DENIED_ORDER,
        CHECKOUT_FAILED,

        // Enrollments & Access Success
        ENROLLMENT_CREATED,
        MY_COURSES_RETRIEVED,
        LESSON_CONTENT_RETRIEVED,

        // Enrollments & Access Errors
        ENROLLMENT_NOT_FOUND,
        ALREADY_ENROLLED,
        LESSON_ACCESS_DENIED,
        LESSON_NOT_FOUND_OR_INACCESSIBLE
    }
}
