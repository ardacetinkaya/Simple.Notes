import React, { useState } from 'react';
import 'bootstrap/dist/css/bootstrap.min.css';
import './App.css';
import { NotesContainer, SaveNoteModal } from './components';
import { useNotes } from './hooks/useNotes';




function App() {
    const { notes, loading, error, refetch, addNote, updateNote, deleteNote, searchNotes, sortNotes } = useNotes();
    const [showModal, setShowModal] = useState(false);
    const [editingNote, setEditingNote] = useState(null);

    const handleShowAddModal = () => {
        setEditingNote(null);
        setShowModal(true);
    };

    const handleShowEditModal = (note) => {
        setEditingNote(note);
        setShowModal(true);
    };

    const handleCloseModal = () => {
        setShowModal(false);
        setEditingNote(null);
    };

    const handleSearch = (searchTerm) => {
        searchNotes(searchTerm);
    };

    const handleSort = (sortOrder) => {
        sortNotes(sortOrder);
    };

    return (
        <div className="container mt-4">
            <div className="row">
                <div className="col-md-12">
                    <h1 className="mb-4">Notes Application</h1>
                    <NotesContainer 
                        notes={notes} 
                        loading={loading} 
                        error={error} 
                        onRefresh={refetch} 
                        onAddNote={handleShowAddModal} 
                        onDeleteNote={deleteNote} 
                        onEditNote={handleShowEditModal}
                        onSearch={handleSearch}
                        onSort={handleSort}
                    />
                    <SaveNoteModal show={showModal} onHide={handleCloseModal} onAddNote={addNote} onUpdateNote={updateNote} editingNote={editingNote} />
                </div>
            </div>
        </div>
    );
}

export default App;