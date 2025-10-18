import React, { useState, useEffect } from 'react';

const SaveNoteModal = ({ show, onHide, onAddNote, onUpdateNote, editingNote }) => {
    const [content, setContent] = useState('');
    const [category, setCategory] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);

    const isEditMode = !!editingNote;

    // Predefined category options
    // TODO: Might have some lookup from backend in future
    const categoryOptions = [
        'grocery',
        'project', 
        'work',
        'home',
        'kids',
        'school',
        'movies',
        'music'
    ];

    useEffect(() => {
        if (editingNote) {
            setContent(editingNote.content || '');
            setCategory(editingNote.category || '');
        } else {
            setContent('');
            setCategory('');
        }
    }, [editingNote]);

    const handleSubmit = async (e) => {
        e.preventDefault();

        setIsSubmitting(true);
        let success;
        
        if (isEditMode) {
            success = await onUpdateNote(editingNote.id, content.trim(), category || null);
        } else {
            success = await onAddNote(content.trim(), category || null);
        }
        
        if (success) {
            setContent('');
            setCategory('');
            onHide();
        }
        setIsSubmitting(false);
    };

    const handleClose = () => {
        setContent('');
        setCategory('');
        onHide();
    };

    if (!show) {
        return null;
    }

    return (
        <div className="modal show d-block" tabIndex="-1" style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
            <div className="modal-dialog modal-dialog-centered modal-lg">
                <div className="modal-content">
                    <div className="modal-header">
                        <h5 className="modal-title">{isEditMode ? 'Edit Note' : 'Add New Note'}</h5>
                        <button type="button" className="btn-close" onClick={handleClose} disabled={isSubmitting}></button>
                    </div>
                    <form onSubmit={handleSubmit}>
                        <div className="modal-body">
                            <div className="mb-3">
                                <label htmlFor="noteContent" className="form-label">Content *</label>
                                <textarea
                                    id="noteContent"
                                    className="form-control"
                                    rows="7"
                                    value={content}
                                    onChange={(e) => setContent(e.target.value)}
                                    placeholder="Enter your note content..."
                                    required
                                    disabled={isSubmitting}
                                />
                            </div>
                            <div className="mb-3">
                                <label htmlFor="noteCategory" className="form-label">Category</label>
                                <select id="noteCategory" className="form-select" value={category} onChange={(e) => setCategory(e.target.value)} disabled={isSubmitting}>
                                    <option value="">Select category (optional)</option>
                                    {
                                        categoryOptions.map((option) => (
                                            <option key={option} value={option}>
                                                {option.charAt(0).toUpperCase() + option.slice(1)}
                                            </option>
                                        ))
                                    }
                                </select>
                            </div>
                        </div>
                        <div className="modal-footer">
                            <button type="button" className="btn btn-secondary" onClick={handleClose} disabled={isSubmitting}>Cancel</button>
                            <button type="submit" className="btn btn-primary" disabled={isSubmitting || !content.trim()}>
                                {isSubmitting 
                                    ? (isEditMode ? 'Updating...' : 'Adding...') 
                                    : (isEditMode ? 'Update Note' : 'Add Note')
                                }
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default SaveNoteModal;