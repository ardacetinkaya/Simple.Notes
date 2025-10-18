/**
 * Formats a date string into a human-readable format
 * @param {string} dateString - ISO date string
 * @returns {string} Formatted date string
 */
export const formatDate = (dateString) => {
    return new Date(dateString).toLocaleString('en-GB');
};

//TODO: make utilities descriptive enough to help developers to understand their purpose