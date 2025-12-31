import { useState } from 'react';
import { User, Phone, Mail, MessageSquare, Send, Edit, Save, X } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Card, CardContent, CardHeader, CardTitle } from '../../../shared/card';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from '../../../shared/dialog';
import { Textarea } from '../../../shared/textarea';
import { Label } from '../../../shared/label';
import { Input } from '../../../shared/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '../../../shared/select';
import { currentStudent, currentParent } from '../../../shared/api/parentMockData';

export function ParentProfilePage() {
  const [messageModalOpen, setMessageModalOpen] = useState(false);
  const [messageType, setMessageType] = useState<string>('general');
  const [messageText, setMessageText] = useState('');
  const [isEditingInfo, setIsEditingInfo] = useState(false);
  const [editFormData, setEditFormData] = useState({
    fullName: '',
    phone: '',
    email: '',
  });
  const [isEditingStudent, setIsEditingStudent] = useState(false);
  const [editStudentData, setEditStudentData] = useState({
    fullName: '',
    dateOfBirth: '',
    university: '',
    city: '',
  });

  const handleSendMessage = () => {
    // In a real app, this would send the message to the curator
    console.log('Sending message:', { type: messageType, text: messageText });
    setMessageModalOpen(false);
    setMessageType('general');
    setMessageText('');
  };

  const handleStartEditInfo = () => {
    setEditFormData({
      fullName: currentParent.fullName,
      phone: currentParent.phone,
      email: currentParent.email,
    });
    setIsEditingInfo(true);
  };

  const handleCancelEditInfo = () => {
    setIsEditingInfo(false);
  };

  const handleSaveEditInfo = () => {
    // In a real app, this would save the changes
    console.log('Saving parent info:', editFormData);
    setIsEditingInfo(false);
  };

  const handleStartEditStudent = () => {
    setEditStudentData({
      fullName: currentStudent.fullName,
      dateOfBirth: currentStudent.dateOfBirth,
      university: currentStudent.university || '',
      city: currentStudent.city || '',
    });
    setIsEditingStudent(true);
  };

  const handleCancelEditStudent = () => {
    setIsEditingStudent(false);
  };

  const handleSaveEditStudent = () => {
    // In a real app, this would save the changes
    console.log('Saving student info:', editStudentData);
    setIsEditingStudent(false);
  };

  return (
    <div className="p-4 md:p-6 max-w-5xl mx-auto">
      {/* Page Title */}
      <div className="mb-6">
        <h1 className="text-2xl text-[#172B4D] mb-1">Профіль</h1>
        <p className="text-sm text-[#5E6C84]">
          Контактна інформація та дані студента
        </p>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Parent Info */}
        <Card className="bg-white border-[#DFE1E6]">
          <CardHeader>
            <div className="flex items-center justify-between">
              <CardTitle className="text-base text-[#172B4D] flex items-center gap-2">
                <User className="w-5 h-5 text-[#5E6C84]" />
                Контактна особа (Батько/Мати)
              </CardTitle>
              {!isEditingInfo && (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={handleStartEditInfo}
                  className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                >
                  <Edit className="w-4 h-4 mr-2" />
                  Редагувати
                </Button>
              )}
            </div>
          </CardHeader>
          <CardContent className="space-y-4">
            <div>
              <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                Прізвище, Ім'я, По батькові
              </Label>
              {isEditingInfo ? (
                <Input
                  value={editFormData.fullName}
                  onChange={(e) =>
                    setEditFormData({ ...editFormData, fullName: e.target.value })
                  }
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                />
              ) : (
                <p className="text-sm text-[#172B4D]">{currentParent.fullName}</p>
              )}
            </div>
            <div>
              <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                Телефон
              </Label>
              {isEditingInfo ? (
                <Input
                  value={editFormData.phone}
                  onChange={(e) =>
                    setEditFormData({ ...editFormData, phone: e.target.value })
                  }
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                />
              ) : (
                <div className="flex items-center gap-2">
                  <Phone className="w-4 h-4 text-[#5E6C84]" />
                  <p className="text-sm text-[#172B4D]">{currentParent.phone}</p>
                </div>
              )}
            </div>
            <div>
              <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                Email
              </Label>
              {isEditingInfo ? (
                <Input
                  type="email"
                  value={editFormData.email}
                  onChange={(e) =>
                    setEditFormData({ ...editFormData, email: e.target.value })
                  }
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                />
              ) : (
                <div className="flex items-center gap-2">
                  <Mail className="w-4 h-4 text-[#5E6C84]" />
                  <p className="text-sm text-[#172B4D]">{currentParent.email}</p>
                </div>
              )}
            </div>
            {isEditingInfo && (
              <div className="flex gap-3 pt-2 border-t border-[#DFE1E6]">
                <Button
                  onClick={handleSaveEditInfo}
                  className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm"
                >
                  <Save className="w-4 h-4 mr-2" />
                  Зберегти зміни
                </Button>
                <Button
                  variant="outline"
                  onClick={handleCancelEditInfo}
                  className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm"
                >
                  <X className="w-4 h-4 mr-2" />
                  Скасувати
                </Button>
              </div>
            )}
          </CardContent>
        </Card>

        {/* Student Info */}
        <Card className="bg-white border-[#DFE1E6]">
          <CardHeader>
            <div className="flex items-center justify-between">
              <CardTitle className="text-base text-[#172B4D] flex items-center gap-2">
                <User className="w-5 h-5 text-[#5E6C84]" />
                Дані студента
              </CardTitle>
              {!isEditingStudent && (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={handleStartEditStudent}
                  className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                >
                  <Edit className="w-4 h-4 mr-2" />
                  Редагувати
                </Button>
              )}
            </div>
          </CardHeader>
          <CardContent className="space-y-4">
            <div>
              <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                Прізвище, Ім'я, По батькові
              </Label>
              {isEditingStudent ? (
                <Input
                  value={editStudentData.fullName}
                  onChange={(e) =>
                    setEditStudentData({ ...editStudentData, fullName: e.target.value })
                  }
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                />
              ) : (
                <p className="text-sm text-[#172B4D]">{currentStudent.fullName}</p>
              )}
            </div>
            <div>
              <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                Дата народження
              </Label>
              {isEditingStudent ? (
                <Input
                  type="date"
                  value={editStudentData.dateOfBirth}
                  onChange={(e) =>
                    setEditStudentData({ ...editStudentData, dateOfBirth: e.target.value })
                  }
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                />
              ) : (
                <p className="text-sm text-[#172B4D]">{currentStudent.dateOfBirth}</p>
              )}
            </div>
            {currentStudent.university && (
              <div>
                <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                  Університет
                </Label>
                {isEditingStudent ? (
                  <Input
                    value={editStudentData.university}
                    onChange={(e) =>
                      setEditStudentData({ ...editStudentData, university: e.target.value })
                    }
                    className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                  />
                ) : (
                  <p className="text-sm text-[#172B4D]">{currentStudent.university}</p>
                )}
              </div>
            )}
            {currentStudent.city && (
              <div>
                <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                  Місто навчання
                </Label>
                {isEditingStudent ? (
                  <Input
                    value={editStudentData.city}
                    onChange={(e) =>
                      setEditStudentData({ ...editStudentData, city: e.target.value })
                    }
                    className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] w-full"
                  />
                ) : (
                  <p className="text-sm text-[#172B4D]">{currentStudent.city}</p>
                )}
              </div>
            )}
            <div>
              <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                Поточний етап
              </Label>
              <span className="inline-block px-2 py-1 bg-[#DEEBFF] text-[#0052CC] rounded-md text-xs">
                {currentStudent.currentStage}
              </span>
            </div>
            {isEditingStudent && (
              <div className="flex gap-3 pt-2 border-t border-[#DFE1E6]">
                <Button
                  onClick={handleSaveEditStudent}
                  className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm"
                >
                  <Save className="w-4 h-4 mr-2" />
                  Зберегти зміни
                </Button>
                <Button
                  variant="outline"
                  onClick={handleCancelEditStudent}
                  className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm"
                >
                  <X className="w-4 h-4 mr-2" />
                  Скасувати
                </Button>
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      {/* Curator Card */}
      <Card className="bg-white border-[#DFE1E6] mt-6">
        <CardHeader>
          <CardTitle className="text-base text-[#172B4D] flex items-center gap-2">
            <MessageSquare className="w-5 h-5 text-[#5E6C84]" />
            Ваш куратор
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="space-y-4">
              <div>
                <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                  Ім'я
                </Label>
                <p className="text-sm text-[#172B4D]">{currentParent.curatorName}</p>
              </div>
              <div>
                <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                  Телефон
                </Label>
                <div className="flex items-center gap-2">
                  <Phone className="w-4 h-4 text-[#5E6C84]" />
                  <a
                    href={`tel:${currentParent.curatorPhone}`}
                    className="text-sm text-[#0052CC] hover:underline"
                  >
                    {currentParent.curatorPhone}
                  </a>
                </div>
              </div>
              <div>
                <Label className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1 block">
                  Email
                </Label>
                <div className="flex items-center gap-2">
                  <Mail className="w-4 h-4 text-[#5E6C84]" />
                  <a
                    href={`mailto:${currentParent.curatorEmail}`}
                    className="text-sm text-[#0052CC] hover:underline"
                  >
                    {currentParent.curatorEmail}
                  </a>
                </div>
              </div>
            </div>
            <div className="flex items-center justify-center md:justify-end">
              <Button
                onClick={() => setMessageModalOpen(true)}
                className="bg-[#0052CC] hover:bg-[#0747A6] text-white w-full md:w-auto"
              >
                <MessageSquare className="w-4 h-4 mr-2" />
                Написати повідомлення
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Help section */}
      <div className="mt-6 p-4 bg-[#DEEBFF] border border-[#B3D4FF] rounded-md">
        <p className="text-sm text-[#172B4D]">
          Якщо у вас є питання щодо документів, дедлайнів або процесу вступу, ви можете звернутися до свого куратора через форму повідомлення або за вказаними контактами.
        </p>
      </div>

      {/* Message Modal */}
      <Dialog open={messageModalOpen} onOpenChange={setMessageModalOpen}>
        <DialogContent className="bg-white border border-[#DFE1E6] max-w-lg">
          <DialogHeader>
            <DialogTitle className="text-[#172B4D] text-lg">
              Написати куратору
            </DialogTitle>
            <DialogDescription className="text-[#5E6C84] text-sm mt-1">
              Відправте повідомлення {currentParent.curatorName}
            </DialogDescription>
          </DialogHeader>

          <div className="py-4 space-y-4">
            {/* Message type */}
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Тема
              </Label>
              <Select value={messageType} onValueChange={setMessageType}>
                <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="general">Загальне питання</SelectItem>
                  <SelectItem value="document">Питання про документ</SelectItem>
                  <SelectItem value="deadline">Питання про дедлайн</SelectItem>
                  <SelectItem value="visit">Питання про візит</SelectItem>
                  <SelectItem value="other">Інше</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Message text */}
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Повідомлення
              </Label>
              <Textarea
                placeholder="Опишіть ваше питання або запит..."
                value={messageText}
                onChange={(e) => setMessageText(e.target.value)}
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] min-h-[120px]"
              />
            </div>
          </div>

          <DialogFooter>
            <Button
              variant="outline"
              onClick={() => setMessageModalOpen(false)}
              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
            >
              Скасувати
            </Button>
            <Button
              onClick={handleSendMessage}
              disabled={!messageText.trim()}
              className="bg-[#0052CC] hover:bg-[#0747A6] text-white disabled:opacity-50 disabled:cursor-not-allowed"
            >
              <Send className="w-4 h-4 mr-2" />
              Відправити
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}