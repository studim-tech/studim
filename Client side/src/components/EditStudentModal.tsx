import { useState } from 'react';
import { X } from 'lucide-react';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from './ui/dialog';
import { Button } from './ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import type { Student, Stage } from '../lib/mockData';
import { curators } from '../lib/mockData';

interface EditStudentModalProps {
  open: boolean;
  onClose: () => void;
  student: Student;
  onSave: (updatedData: Partial<Student>) => void;
}

export function EditStudentModal({ open, onClose, student, onSave }: EditStudentModalProps) {
  const [formData, setFormData] = useState({
    name: student.name,
    dateOfBirth: '', // Add this field
    passportNumber: '', // Add this field
    email: student.email,
    phone: student.phone,
    telegram: '', // Add this field
    whatsapp: '', // Add this field
    parentName: student.parentName,
    parentPhone: student.parentPhone,
    city: student.city,
    university: student.university,
    program: student.program,
    academicYear: '', // Add this field
    curator: student.curator,
    stage: student.stage,
  });

  const [errors, setErrors] = useState<Record<string, string>>({});

  const stages: Stage[] = [
    'Application',
    'Contract & Payment',
    'University Admission',
    'Nostrification',
    'Residence Permit',
    'Arrived & Studying'
  ];

  const validateForm = () => {
    const newErrors: Record<string, string> = {};
    
    if (!formData.name.trim()) newErrors.name = 'Name is required';
    if (!formData.email.trim()) newErrors.email = 'Email is required';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) {
      newErrors.email = 'Invalid email format';
    }
    if (!formData.phone.trim()) newErrors.phone = 'Phone is required';
    if (!formData.city.trim()) newErrors.city = 'City is required';
    if (!formData.university.trim()) newErrors.university = 'University is required';
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (validateForm()) {
      onSave(formData);
      onClose();
    }
  };

  const handleChange = (field: string, value: string) => {
    setFormData(prev => ({ ...prev, [field]: value }));
    if (errors[field]) {
      setErrors(prev => ({ ...prev, [field]: '' }));
    }
  };

  return (
    <Dialog open={open} onOpenChange={onClose}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto bg-white border border-[#DFE1E6] p-0">
        <DialogHeader className="border-b border-[#DFE1E6] px-6 py-4">
          <div className="flex items-center justify-between">
            <DialogTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
              Edit Student Information
            </DialogTitle>
            <button onClick={onClose} className="text-[#5E6C84] hover:text-[#172B4D]">
              <X className="w-4 h-4" />
            </button>
          </div>
          <DialogDescription className="sr-only">
            Edit student personal information, contacts, and study details
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit} className="px-6 py-4">
          {/* Personal Info */}
          <div className="mb-6">
            <h3 className="text-xs text-[#5E6C84] uppercase tracking-wide mb-3 border-b border-[#DFE1E6] pb-2">
              Personal Information
            </h3>
            <div className="grid grid-cols-2 gap-4">
              <div className="col-span-2">
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Full Name *
                </label>
                <input
                  type="text"
                  value={formData.name}
                  onChange={(e) => handleChange('name', e.target.value)}
                  className={`w-full px-3 py-1.5 bg-[#FAFBFC] border rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors ${
                    errors.name ? 'border-[#DE350B]' : 'border-[#DFE1E6]'
                  }`}
                />
                {errors.name && (
                  <p className="text-xs text-[#DE350B] mt-1">{errors.name}</p>
                )}
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Date of Birth
                </label>
                <input
                  type="date"
                  value={formData.dateOfBirth}
                  onChange={(e) => handleChange('dateOfBirth', e.target.value)}
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Passport / ID Number
                </label>
                <input
                  type="text"
                  value={formData.passportNumber}
                  onChange={(e) => handleChange('passportNumber', e.target.value)}
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
            </div>
          </div>

          {/* Contacts */}
          <div className="mb-6">
            <h3 className="text-xs text-[#5E6C84] uppercase tracking-wide mb-3 border-b border-[#DFE1E6] pb-2">
              Contacts
            </h3>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Phone *
                </label>
                <input
                  type="text"
                  value={formData.phone}
                  onChange={(e) => handleChange('phone', e.target.value)}
                  className={`w-full px-3 py-1.5 bg-[#FAFBFC] border rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors ${
                    errors.phone ? 'border-[#DE350B]' : 'border-[#DFE1E6]'
                  }`}
                />
                {errors.phone && (
                  <p className="text-xs text-[#DE350B] mt-1">{errors.phone}</p>
                )}
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Email *
                </label>
                <input
                  type="email"
                  value={formData.email}
                  onChange={(e) => handleChange('email', e.target.value)}
                  className={`w-full px-3 py-1.5 bg-[#FAFBFC] border rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors ${
                    errors.email ? 'border-[#DE350B]' : 'border-[#DFE1E6]'
                  }`}
                />
                {errors.email && (
                  <p className="text-xs text-[#DE350B] mt-1">{errors.email}</p>
                )}
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Telegram
                </label>
                <input
                  type="text"
                  value={formData.telegram}
                  onChange={(e) => handleChange('telegram', e.target.value)}
                  placeholder="@username"
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  WhatsApp
                </label>
                <input
                  type="text"
                  value={formData.whatsapp}
                  onChange={(e) => handleChange('whatsapp', e.target.value)}
                  placeholder="+380 XX XXX XXXX"
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
            </div>
          </div>

          {/* Parents */}
          <div className="mb-6">
            <h3 className="text-xs text-[#5E6C84] uppercase tracking-wide mb-3 border-b border-[#DFE1E6] pb-2">
              Parents
            </h3>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Parent Name
                </label>
                <input
                  type="text"
                  value={formData.parentName}
                  onChange={(e) => handleChange('parentName', e.target.value)}
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Parent Phone
                </label>
                <input
                  type="text"
                  value={formData.parentPhone}
                  onChange={(e) => handleChange('parentPhone', e.target.value)}
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
            </div>
          </div>

          {/* Study Info */}
          <div className="mb-6">
            <h3 className="text-xs text-[#5E6C84] uppercase tracking-wide mb-3 border-b border-[#DFE1E6] pb-2">
              Study Information
            </h3>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  City *
                </label>
                <input
                  type="text"
                  value={formData.city}
                  onChange={(e) => handleChange('city', e.target.value)}
                  className={`w-full px-3 py-1.5 bg-[#FAFBFC] border rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors ${
                    errors.city ? 'border-[#DE350B]' : 'border-[#DFE1E6]'
                  }`}
                />
                {errors.city && (
                  <p className="text-xs text-[#DE350B] mt-1">{errors.city}</p>
                )}
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  University *
                </label>
                <input
                  type="text"
                  value={formData.university}
                  onChange={(e) => handleChange('university', e.target.value)}
                  className={`w-full px-3 py-1.5 bg-[#FAFBFC] border rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors ${
                    errors.university ? 'border-[#DE350B]' : 'border-[#DFE1E6]'
                  }`}
                />
                {errors.university && (
                  <p className="text-xs text-[#DE350B] mt-1">{errors.university}</p>
                )}
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Study Program
                </label>
                <input
                  type="text"
                  value={formData.program}
                  onChange={(e) => handleChange('program', e.target.value)}
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Academic Year / Intake
                </label>
                <input
                  type="text"
                  value={formData.academicYear}
                  onChange={(e) => handleChange('academicYear', e.target.value)}
                  placeholder="2024/2025"
                  className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
              </div>
            </div>
          </div>

          {/* CRM Fields */}
          <div className="mb-6">
            <h3 className="text-xs text-[#5E6C84] uppercase tracking-wide mb-3 border-b border-[#DFE1E6] pb-2">
              CRM Fields
            </h3>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Assigned Curator
                </label>
                <Select value={formData.curator} onValueChange={(value) => handleChange('curator', value)}>
                  <SelectTrigger className="bg-[#FAFBFC]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {curators.map(curator => (
                      <SelectItem key={curator.name} value={curator.name}>
                        {curator.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
              <div>
                <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                  Current Stage
                </label>
                <Select value={formData.stage} onValueChange={(value) => handleChange('stage', value as Stage)}>
                  <SelectTrigger className="bg-[#FAFBFC]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {stages.map(stage => (
                      <SelectItem key={stage} value={stage}>
                        {stage}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
            </div>
          </div>

          {/* Actions */}
          <div className="flex justify-end gap-3 pt-4 border-t border-[#DFE1E6]">
            <Button
              type="button"
              variant="outline"
              onClick={onClose}
              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm px-4 py-2"
            >
              Cancel
            </Button>
            <Button
              type="submit"
              className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm px-4 py-2"
            >
              Save Changes
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  );
}