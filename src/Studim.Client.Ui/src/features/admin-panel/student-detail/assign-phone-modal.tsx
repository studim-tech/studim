import { useState } from 'react';
import { Phone } from 'lucide-react';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter } from '../../../shared/dialog';
import { Button } from '../../../shared/button';
import { slovakPhones } from '../../../shared/api/mockData';

interface AssignPhoneModalProps {
  open: boolean;
  onClose: () => void;
  onAssign: (phoneId: string) => void;
  currentPhoneId?: string;
  studentName: string;
}

export function AssignPhoneModal({ open, onClose, onAssign, currentPhoneId, studentName }: AssignPhoneModalProps) {
  const [selectedPhoneId, setSelectedPhoneId] = useState<string | null>(currentPhoneId || null);

  const availablePhones = slovakPhones.filter(phone => 
    phone.status === 'In stock' || phone.id === currentPhoneId
  );

  const handleAssign = () => {
    if (selectedPhoneId) {
      onAssign(selectedPhoneId);
      onClose();
    }
  };

  return (
    <Dialog open={open} onOpenChange={onClose}>
      <DialogContent className="max-w-3xl max-h-[80vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>
            {currentPhoneId ? 'Change' : 'Assign'} Slovak Phone Number
          </DialogTitle>
          <DialogDescription>
            {currentPhoneId 
              ? `Select a new phone number for ${studentName}`
              : `Select an available phone number for ${studentName}`
            }
          </DialogDescription>
        </DialogHeader>

        <div className="py-4">
          {availablePhones.length === 0 ? (
            <div className="text-center py-8">
              <Phone className="w-12 h-12 text-gray-400 mx-auto mb-3" />
              <p className="text-sm text-gray-500">No phone numbers available in stock</p>
              <p className="text-xs text-gray-400 mt-1">Please add new SIM cards to the registry first</p>
            </div>
          ) : (
            <div className="border border-gray-200 rounded-md overflow-hidden">
              <table className="w-full">
                <thead>
                  <tr className="border-b border-gray-200 bg-gray-50">
                    <th className="text-left py-3 px-4 text-sm text-gray-600">Select</th>
                    <th className="text-left py-3 px-4 text-sm text-gray-600">Phone Number</th>
                    <th className="text-left py-3 px-4 text-sm text-gray-600">Operator</th>
                    <th className="text-left py-3 px-4 text-sm text-gray-600">Type</th>
                    <th className="text-left py-3 px-4 text-sm text-gray-600">Notes</th>
                  </tr>
                </thead>
                <tbody>
                  {availablePhones.map(phone => (
                    <tr 
                      key={phone.id} 
                      className={`border-b border-gray-100 cursor-pointer transition-colors ${
                        selectedPhoneId === phone.id 
                          ? 'bg-indigo-50' 
                          : 'hover:bg-gray-50'
                      }`}
                      onClick={() => setSelectedPhoneId(phone.id)}
                    >
                      <td className="py-3 px-4">
                        <input
                          type="radio"
                          checked={selectedPhoneId === phone.id}
                          onChange={() => setSelectedPhoneId(phone.id)}
                          className="w-4 h-4 text-indigo-600 focus:ring-indigo-500"
                        />
                      </td>
                      <td className="py-3 px-4 font-mono text-sm">
                        {phone.number}
                        {phone.id === currentPhoneId && (
                          <span className="ml-2 text-xs text-gray-500">(current)</span>
                        )}
                      </td>
                      <td className="py-3 px-4">
                        <span className={`inline-flex items-center px-2 py-1 rounded text-xs ${
                          phone.operator === 'Orange' ? 'bg-orange-100 text-orange-700' :
                          phone.operator === 'Telekom' ? 'bg-purple-100 text-purple-700' :
                          'bg-blue-100 text-blue-700'
                        }`}>
                          {phone.operator}
                        </span>
                      </td>
                      <td className="py-3 px-4 text-sm">{phone.type}</td>
                      <td className="py-3 px-4 text-sm text-gray-600">{phone.notes || '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>

        <DialogFooter>
          <Button variant="outline" onClick={onClose}>
            Cancel
          </Button>
          <Button 
            onClick={handleAssign} 
            disabled={!selectedPhoneId || availablePhones.length === 0}
            className="bg-indigo-600 hover:bg-indigo-700"
          >
            {currentPhoneId ? 'Change Number' : 'Assign Number'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}