export interface Tank {
  id: number;
  name: string;
  capacity: number;
  currentLevel: number;
  fillPercentage: number;
  status: TankStatus;
  lastUpdated: string;
  isActive: boolean;
}

export interface TankDetail extends Tank {
  criticalLevel: number;
  warningLevel: number;
  readingHistory?: SensorReading[];
}

export interface SensorReading {
  id: number;
  level: number;
  timestamp: string;
  notes?: string;
}

export enum TankStatus {
  Normal = 0,
  Warning = 1,
  Critical = 2
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}

export interface UpdateTankLevelRequest {
  tankId: number;
  level: number;
  timestamp?: string;
  notes?: string;
}