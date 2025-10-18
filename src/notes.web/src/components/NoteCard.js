import React, { useState } from 'react';
import { formatDate } from '../utils/dateUtils';

const NoteCard = ({ note, onDelete, onEdit }) => {
    const [isDeleting, setIsDeleting] = useState(false);

    const handleDelete = async (e) => {
        e.stopPropagation();
        if (window.confirm('Are you sure you want to delete this note?')) {
            setIsDeleting(true);
            try {
                await onDelete(note.id);
            } finally {
                setIsDeleting(false);
            }
        }
    };

    const handleCardClick = () => {
        if (!isDeleting) {
            onEdit(note);
        }
    };

    const renderCategory = () => {
        if (!note.category) return null;
        return (
            <span className="badge bg-secondary mb-2">
                {note.category}
            </span>
        );
    };

    const renderUpdatedAt = () => {
        if (!note.updatedAt) return null;
        return (
            <small className="d-block">
                Updated: {formatDate(note.updatedAt)}
            </small>
        );
    };


    return (
        <div className="col-md-6 col-lg-4 mb-3">
            <div className="card h-100" style={{ cursor: 'pointer' }} onClick={handleCardClick}title="Click to edit note">
                <div className="card-body">
                    <div className="d-flex justify-content-between align-items-start mb-2">
                        <div className="flex-grow-1">
                            {renderCategory()}
                        </div>
                        <button className="btn btn-danger btn-sm" onClick={handleDelete} disabled={isDeleting} title="Delete note" style={{ zIndex: 1 }}>
                            {isDeleting ? (
                                <span className="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
                            ) : "Delete"}
                        </button>
                    </div>
                    <p className="card-text">{note.content}</p>
                </div>
                <div className="card-footer text-muted">
                    <small>
                        Created: {formatDate(note.createdAt)}
                    </small>
                    {renderUpdatedAt()}
                    <div className="mt-1">
                        <small className="text-primary">
                            <em>Click to edit</em>
                        </small>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default NoteCard;