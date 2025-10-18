import React from 'react';
import NoteCard from './NoteCard';
import EmptyState from './EmptyState';

const NotesList = ({ notes, onDeleteNote, onEditNote }) => {
    if (notes.length === 0) {
        return <EmptyState />;
    }

    return (
        <div className="row">
            {
                notes.map((note) => (
                    <NoteCard key={note.id} note={note} onDelete={onDeleteNote} onEdit={onEditNote}/>
                ))
            }
        </div>
    );
};

export default NotesList;