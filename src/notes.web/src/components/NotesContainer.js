import React from 'react';
import NotesHeader from './NotesHeader';
import NotesList from './NotesList';
import LoadingSpinner from './LoadingSpinner';
import ErrorAlert from './ErrorAlert';

const NotesContainer = ({ notes, loading, error, onRefresh, onAddNote, onDeleteNote, onEditNote, onSearch, onSort }) => {
    
    const renderLoading = () => <LoadingSpinner />;
    
    const renderError = () => (
        <div className="notes-container">
            <NotesHeader onRefresh={onRefresh} onAddNote={onAddNote} onSearch={onSearch} onSort={onSort} />
            <ErrorAlert message={error} />
        </div>
    );
    
    const renderNotes = () => (
        <div className="notes-container">
            <NotesHeader onRefresh={onRefresh} onAddNote={onAddNote} onSearch={onSearch} onSort={onSort} />
            <NotesList notes={notes} onDeleteNote={onDeleteNote} onEditNote={onEditNote} />
        </div>
    );
    
    // Main render logic
    if (loading) 
        return renderLoading();
    if (error) 
        return renderError();
    
    return renderNotes();
};

export default NotesContainer;