import React from 'react';

const ErrorAlert = ({ message }) => {
    return (
        <div className="alert alert-danger" role="alert">Error: {message}</div>
    );
};

export default ErrorAlert;