import { useState, useEffect } from 'react';

//Some kind of middleware to manage API calls and state for the UI application

const config = {
    environment: process.env.NODE_ENV || 'development',
    API_BASE_URL: process.env['REACT_APP_API_ENDPOINT']
};

export const useNotes = () => {
    const [notes, setNotes] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    const fetchNotes = async (sortBy = 'desc') => {
        try {
            setLoading(true);
            setError(null);
            const response = await fetch(`${config.API_BASE_URL}/v1/notes?sortBy=${sortBy}`);
            if (response.status === 204) {
                setNotes([]);
            } else if (response.ok) {
                const data = await response.json();
                setNotes(data);
            } else {
                setError(`Error fetching notes: ${response.statusText}`);
            }
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    };

    const addNote = async (content, category = null) => {
        try {
            const response = await fetch(`${config.API_BASE_URL}/v1/notes`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    content,
                    category
                }),
            });

            if (!response.ok) {
                if (response.status === 400) {
                    const errorData = await response.json();
                    throw new Error(`Please correct the following errors: ${JSON.stringify(errorData)}`);
                }
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            // Refresh the notes list after successful creation
            await fetchNotes();
            return true;
        } catch (err) {
            setError(err.message);
            return false;
        }
    };

    const deleteNote = async (noteId) => {
        try {
            const response = await fetch(`${config.API_BASE_URL}/v1/notes/${noteId}`, {
                method: 'DELETE',
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            // Refresh the notes list after successful deletion
            await fetchNotes();
            return true;
        } catch (err) {
            setError(err.message);
            return false;
        }
    };

    const updateNote = async (noteId, content, category = null) => {
        try {
            const response = await fetch(`${config.API_BASE_URL}/v1/notes/${noteId}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    content,
                    category
                }),
            });

            if (!response.ok) {

                if (response.status === 400) {
                    const errorData = await response.json();
                    throw new Error(`Please correct the following errors: ${JSON.stringify(errorData)}`);
                }

                throw new Error(`HTTP error! status: ${response.status}`);
            }

            // Refresh the notes list after successful update
            await fetchNotes();
            return true;
        } catch (err) {
            setError(err.message);
            return false;
        }
    };

    const searchNotes = async (searchTerm) => {
        try {
            setLoading(true);
            setError(null);

            if (!searchTerm || searchTerm.trim() === '') {
                // If search term is empty, fetch all notes
                await fetchNotes();
                return;
            }

            const response = await fetch(`${config.API_BASE_URL}/v1/notes/search?q=${encodeURIComponent(searchTerm.trim())}`);
            
            if (response.status === 204) {
                setNotes([]);
            } else if (response.ok) {
                const data = await response.json();
                setNotes(data);
            } else {
                setError(`Error searching notes: ${response.statusText}`);
            }
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    };

    const sortNotes = async (sortOrder) => {
        try {
            setLoading(true);
            setError(null);
            const response = await fetch(`${config.API_BASE_URL}/v1/notes?sortBy=${sortOrder}`);

            if (response.status === 204) {
                setNotes([]);
            } else if (response.ok) {
                const data = await response.json();
                setNotes(data);
            } else {
                setError(`Error sorting notes: ${response.statusText}`);
            }
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchNotes();
    }, []);

    return {
        notes,
        loading,
        error,
        refetch: fetchNotes,
        addNote,
        updateNote,
        deleteNote,
        searchNotes,
        sortNotes
    };
};