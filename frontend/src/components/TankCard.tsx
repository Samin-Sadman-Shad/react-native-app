import React from 'react';
import { Tank, TankStatus } from '../types/Tank';
import './TankCard.css';

interface TankCardProps {
  tank: Tank;
  onClick?: (tank: Tank) => void;
}

const TankCard: React.FC<TankCardProps> = ({ tank, onClick }) => {
  const getStatusColor = (status: TankStatus): string => {
    switch (status) {
      case TankStatus.Normal:
        return '#4CAF50'; // Green
      case TankStatus.Warning:
        return '#FF9800'; // Yellow/Orange
      case TankStatus.Critical:
        return '#F44336'; // Red
      default:
        return '#9E9E9E'; // Gray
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

  const fillHeight = Math.max(5, tank.fillPercentage); // Minimum 5% for visibility

  return (
    <div 
      className={`tank-card ${onClick ? 'clickable' : ''}`}
      onClick={() => onClick?.(tank)}
    >
      <div className="tank-header">
        <h3 className="tank-name">{tank.name}</h3>
        <span 
          className="tank-status"
          style={{ backgroundColor: getStatusColor(tank.status) }}
        >
          {getStatusText(tank.status)}
        </span>
      </div>
      
      <div className="tank-visual">
        <div className="tank-container">
          <div 
            className="tank-fill"
            style={{ 
              height: `${fillHeight}%`,
              backgroundColor: getStatusColor(tank.status)
            }}
          />
          <div className="tank-level-text">
            {tank.currentLevel.toFixed(1)}L
          </div>
        </div>
      </div>
      
      <div className="tank-info">
        <div className="tank-percentage">
          {tank.fillPercentage.toFixed(1)}%
        </div>
        <div className="tank-capacity">
          Capacity: {tank.capacity}L
        </div>
        <div className="tank-last-updated">
          Updated: {new Date(tank.lastUpdated).toLocaleTimeString()}
        </div>
      </div>
    </div>
  );
};

export default TankCard;