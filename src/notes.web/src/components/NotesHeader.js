import React, { useState } from 'react';

const NotesHeader = ({ onRefresh, onAddNote, onSearch, onSort }) => {
    const [searchTerm, setSearchTerm] = useState('');
    const [currentSort, setCurrentSort] = useState('desc');

    const handleSearch = (e) => {
        e.preventDefault();
        onSearch(searchTerm);
    };

    const handleClearSearch = () => {
        setSearchTerm('');
        onSearch(''); // This will fetch all notes
    };

    const handleSort = (sortOrder) => {
        setCurrentSort(sortOrder);
        onSort(sortOrder);
    };

    const renderClearButton = () => {
        if (!searchTerm) return null;
        return (
             <button type="button" className="btn btn-outline-secondary" onClick={handleClearSearch}>Clear</button>
        );
    };

    return (
        <div className="mb-3">
            {/* Action buttons row */}
            <div className="d-flex justify-content-between align-items-center mb-3">
                <div className="d-flex gap-2">
                    <button className="btn btn-success" onClick={onAddNote}>Add Note</button>
                    <button className="btn btn-primary" onClick={onRefresh}>Refresh</button>
                </div>
                
                {/* Sort buttons */}
                <div className="d-flex gap-2">
                    <span className="text-muted small align-self-center me-2">Sort by date:</span>
                    <button 
                        className={`btn btn-sm ${currentSort === 'asc' ? 'btn-secondary' : 'btn-outline-secondary'}`}
                        onClick={() => handleSort('asc')}
                        title="Sort oldest first"
                    >
                        ↑ Oldest
                    </button>
                    <button 
                        className={`btn btn-sm ${currentSort === 'desc' ? 'btn-secondary' : 'btn-outline-secondary'}`}
                        onClick={() => handleSort('desc')}
                        title="Sort newest first"
                    >
                        ↓ Newest
                    </button>
                </div>
            </div>
            
            {/* Search row */}
            <div className="row">
                <div className="col-md-8 col-lg-6">
                    <form onSubmit={handleSearch} className="d-flex gap-2">
                        <input
                            type="text"
                            className="form-control"
                            placeholder="Search notes by content or category..."
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                        />
                        <button type="submit" className="btn btn-outline-primary">Search</button>
                        {renderClearButton()}
                    </form>
                </div>
            </div>
        </div>
    );
};

export default NotesHeader;