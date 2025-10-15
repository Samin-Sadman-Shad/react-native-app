import React, { useState, useEffect } from 'react';
import { Tank, TankDetail, TankStatus, UpdateTankLevelRequest } from '../types/Tank';
import { tankApi } from '../services/api';
import './TankDetailModal.css';

interface TankDetailModalProps {
  tank: Tank;
  onClose: () => void;
  onUpdate: () => void;
}

const TankDetailModal: React.FC<TankDetailModalProps> = ({ tank, onClose, onUpdate }) => {
  const [tankDetail, setTankDetail] = useState<TankDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [updating, setUpdating] = useState(false);
  const [newLevel, setNewLevel] = useState('');
  const [notes, setNotes] = useState('');

  useEffect(() => {
    loadTankDetail();
  }, [tank.id]);

  const loadTankDetail = async () => {
    try {
      setLoading(true);
      const response = await tankApi.getTankDetail(tank.id, true, 10);
      if (response.success && response.data) {
        setTankDetail(response.data);
      }
    } catch (error) {
      console.error('Error loading tank detail:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateLevel = async (e: React.FormEvent) => {
    e.preventDefault();
    
    const level = parseFloat(newLevel);
    if (isNaN(level) || level < 0 || level > tank.capacity) {
      alert(`Please enter a valid level between 0 and ${tank.capacity}L`);
      return;
    }

    try {
      setUpdating(true);
      const request: UpdateTankLevelRequest = {
        tankId: tank.id,
        level,
        notes: notes.trim() || undefined,
      };

      const response = await tankApi.updateTankLevel(request);
      if (response.success) {
        setNewLevel('');
        setNotes('');
        onUpdate();
        await loadTankDetail(); // Refresh the detail view
      } else {
        alert(response.message || 'Failed to update tank level');
      }
    } catch (error) {
      console.error('Error updating tank level:', error);
      alert('Failed to update tank level');
    } finally {
      setUpdating(false);
    }
  };

  const getStatusColor = (status: TankStatus): string => {
    switch (status) {
      case TankStatus.Normal:
        return '#4CAF50';
      case TankStatus.Warning:
        return '#FF9800';
      case TankStatus.Critical:
        return '#F44336';
      default:
        return '#9E9E9E';
    }
  };

  const getStatusText = (status: TankStatus): string => {
    switch (status) {
      case TankStatus.Normal:
        return 'Normal';
      case TankStatus.Warning:
        return 'Warning';
      case TankStatus.Critical:
        return 'Critical';
      default:
        return 'Unknown';
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{tank.name} - Details</h2>
          <button className="close-button" onClick={onClose}>×</button>
        </div>

        {loading ? (
          <div className="modal-loading">Loading tank details...</div>
        ) : (
          <div className="modal-body">
            <div className="tank-detail-grid">
              <div className="tank-visual-large">
                <div className="tank-container-large">
                  <div 
                    className="tank-fill-large"
                    style={{ 
                      height: `${Math.max(5, tank.fillPercentage)}%`,
                      backgroundColor: getStatusColor(tank.status)
                    }}
                  />
                  <div className="tank-level-text-large">
                    {tank.currentLevel.toFixed(1)}L
                  </div>
                </div>
                <div className="tank-percentage-large">
                  {tank.fillPercentage.toFixed(1)}%
                </div>
              </div>

              <div className="tank-info-detailed">
                <div className="info-row">
                  <label>Status:</label>
                  <span 
                    className="status-badge"
                    style={{ backgroundColor: getStatusColor(tank.status) }}
                  >
                    {getStatusText(tank.status)}
                  </span>
                </div>
                
                <div className="info-row">
                  <label>Current Level:</label>
                  <span>{tank.currentLevel.toFixed(1)}L</span>
                </div>
                
                <div className="info-row">
                  <label>Capacity:</label>
                  <span>{tank.capacity}L</span>
                </div>
                
                {tankDetail && (
                  <>
                    <div className="info-row">
                      <label>Warning Level:</label>
                      <span>{tankDetail.warningLevel}L</span>
                    </div>
                    
                    <div className="info-row">
                      <label>Critical Level:</label>
                      <span>{tankDetail.criticalLevel}L</span>
                    </div>
                  </>
                )}
                
                <div className="info-row">
                  <label>Last Updated:</label>
                  <span>{new Date(tank.lastUpdated).toLocaleString()}</span>
                </div>
              </div>
            </div>

            <div className="update-section">
              <h3>Update Tank Level</h3>
              <form onSubmit={handleUpdateLevel} className="update-form">
                <div className="form-row">
                  <div className="form-group">
                    <label htmlFor="newLevel">New Level (L):</label>
                    <input
                      type="number"
                      id="newLevel"
                      value={newLevel}
                      onChange={(e) => setNewLevel(e.target.value)}
                      min="0"
                      max={tank.capacity}
                      step="0.1"
                      required
                      disabled={updating}
                    />
                  </div>
                  
                  <div className="form-group">
                    <label htmlFor="notes">Notes (optional):</label>
                    <input
                      type="text"
                      id="notes"
                      value={notes}
                      onChange={(e) => setNotes(e.target.value)}
                      placeholder="Enter any notes..."
                      disabled={updating}
                    />
                  </div>
                </div>
                
                <button 
                  type="submit" 
                  className="update-button"
                  disabled={updating || !newLevel}
                >
                  {updating ? 'Updating...' : 'Update Level'}
                </button>
              </form>
            </div>

            {tankDetail?.readingHistory && tankDetail.readingHistory.length > 0 && (
              <div className="history-section">
                <h3>Recent Readings</h3>
                <div className="readings-list">
                  {tankDetail.readingHistory.slice(0, 5).map((reading) => (
                    <div key={reading.id} className="reading-item">
                      <span className="reading-level">{reading.level.toFixed(1)}L</span>
                      <span className="reading-time">
                        {new Date(reading.timestamp).toLocaleString()}
                      </span>
                      {reading.notes && (
                        <span className="reading-notes">{reading.notes}</span>
                      )}
                    </div>
                  ))}
                </div>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
};

export default TankDetailModal;