import React, { useState, useEffect } from 'react';
import { Tank, TankStatus } from '../types/Tank';
import { tankApi } from '../services/api';
import TankCard from './TankCard';
import TankDetailModal from './TankDetailModal';
import './Dashboard.css';

const Dashboard: React.FC = () => {
  const [tanks, setTanks] = useState<Tank[]>([]);
  const [filteredTanks, setFilteredTanks] = useState<Tank[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [selectedTank, setSelectedTank] = useState<Tank | null>(null);
  const [filter, setFilter] = useState<'all' | 'critical' | 'warning' | 'normal'>('all');
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    loadTanks();
    const interval = setInterval(loadTanks, 30000); // Refresh every 30 seconds
    return () => clearInterval(interval);
  }, []);

  useEffect(() => {
    applyFilters();
  }, [tanks, filter, searchTerm]);

  const loadTanks = async () => {
    try {
      setLoading(true);
      const response = await tankApi.getAllTanks();
      if (response.success && response.data) {
        setTanks(response.data);
        setError(null);
      } else {
        setError(response.message || 'Failed to load tanks');
      }
    } catch (err) {
      setError('Failed to connect to the server');
      console.error('Error loading tanks:', err);
    } finally {
      setLoading(false);
    }
  };

  const applyFilters = () => {
    let filtered = tanks;

    // Apply status filter
    if (filter !== 'all') {
      filtered = filtered.filter(tank => {
        switch (filter) {
          case 'critical':
            return tank.status === TankStatus.Critical;
          case 'warning':
            return tank.status === TankStatus.Warning;
          case 'normal':
            return tank.status === TankStatus.Normal;
          default:
            return true;
        }
      });
    }

    // Apply search filter
    if (searchTerm) {
      filtered = filtered.filter(tank =>
        tank.name.toLowerCase().includes(searchTerm.toLowerCase())
      );
    }

    setFilteredTanks(filtered);
  };

  const getStatusCounts = () => {
    const counts = {
      total: tanks.length,
      critical: tanks.filter(t => t.status === TankStatus.Critical).length,
      warning: tanks.filter(t => t.status === TankStatus.Warning).length,
      normal: tanks.filter(t => t.status === TankStatus.Normal).length,
    };
    return counts;
  };

  const handleTankClick = (tank: Tank) => {
    setSelectedTank(tank);
  };

  const handleModalClose = () => {
    setSelectedTank(null);
  };

  const statusCounts = getStatusCounts();

  if (loading && tanks.length === 0) {
    return (
      <div className="dashboard">
        <div className="loading">Loading tanks...</div>
      </div>
    );
  }

  if (error && tanks.length === 0) {
    return (
      <div className="dashboard">
        <div className="error">
          <h2>Error</h2>
          <p>{error}</p>
          <button onClick={loadTanks} className="retry-button">
            Retry
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <h1>Farm Tank Monitoring System</h1>
        <div className="status-summary">
          <div className="status-card total">
            <span className="count">{statusCounts.total}</span>
            <span className="label">Total Tanks</span>
          </div>
          <div className="status-card critical">
            <span className="count">{statusCounts.critical}</span>
            <span className="label">Critical</span>
          </div>
          <div className="status-card warning">
            <span className="count">{statusCounts.warning}</span>
            <span className="label">Warning</span>
          </div>
          <div className="status-card normal">
            <span className="count">{statusCounts.normal}</span>
            <span className="label">Normal</span>
          </div>
        </div>
      </header>

      <div className="dashboard-controls">
        <div className="search-container">
          <input
            type="text"
            placeholder="Search tanks..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="search-input"
          />
        </div>
        
        <div className="filter-container">
          <label>Filter by status:</label>
          <select
            value={filter}
            onChange={(e) => setFilter(e.target.value as any)}
            className="filter-select"
          >
            <option value="all">All Tanks</option>
            <option value="critical">Critical Only</option>
            <option value="warning">Warning Only</option>
            <option value="normal">Normal Only</option>
          </select>
        </div>

        <button onClick={loadTanks} className="refresh-button" disabled={loading}>
          {loading ? 'Refreshing...' : 'Refresh'}
        </button>
      </div>

      <div className="tanks-grid">
        {filteredTanks.map(tank => (
          <TankCard
            key={tank.id}
            tank={tank}
            onClick={handleTankClick}
          />
        ))}
      </div>

      {filteredTanks.length === 0 && !loading && (
        <div className="no-tanks">
          <p>No tanks found matching the current filters.</p>
        </div>
      )}

      {selectedTank && (
        <TankDetailModal
          tank={selectedTank}
          onClose={handleModalClose}
          onUpdate={loadTanks}
        />
      )}
    </div>
  );
};

export default Dashboard;